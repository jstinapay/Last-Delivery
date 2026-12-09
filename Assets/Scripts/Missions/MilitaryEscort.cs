using System.Collections.Generic;
using LastDelivery.Player;
using LastDelivery.Vehicles;
using LastDelivery.Zombies;
using UnityEngine.InputSystem;
using UnityEngine;

namespace LastDelivery.Missions
{
    public sealed class MilitaryEscort : MonoBehaviour
    {
        [SerializeField] private Transform truck, shutter, staging, guardPost;
        [SerializeField] private SurvivorDefender gunner;
        [SerializeField] private Animator driver;
        [SerializeField] private Transform controls, driverSeat;
        [SerializeField] private Unity.Cinemachine.CinemachineCamera garageCamera;
        [SerializeField] private DeliveryPoint destination;
        [SerializeField] private MotorcycleMount motorcycle;
        [SerializeField] private PlayerMotorcycleRider rider;
        [SerializeField] private GameObject attackers;
        [SerializeField] private Vector3[] route;
        [SerializeField] private AudioSource engine, roadNoise, radio, door;
        [SerializeField] private AudioClip radioClick;

        private enum Phase { Standby, Opening, Staging, Following, Holding }
        private enum EscortFormation { Follow, Lead, Flank }

        [SerializeField] private EscortFormation formation = EscortFormation.Lead;
        [SerializeField, Min(0f)] private float flankOffset = 3.6f;
        [SerializeField] private int flankSide = -1;
        [SerializeField, Min(0f)] private float formationLead = 1.5f;
        [SerializeField, Min(0f)] private float leadDistance = 11f;
        [SerializeField, Min(0f)] private float leadOffset = 3.2f;

        private Phase phase;
        private readonly Collider[] nearby = new Collider[64];
        private Vector3 shutterOpen;
        private float radioUntil, speed, nextProjection, bikeRemaining;
        private string caption;
        private const float RamSpeed = 6f;
        private const float CatchupSpeed = 36f;
        private static readonly Vector3 Hull = new Vector3(1.48f, 1.15f, 2.75f);
        private static readonly Vector3 Bumper = new Vector3(1.42f, 1f, .15f);
        private readonly RaycastHit[] sweepHits = new RaycastHit[64];
        private HashSet<ZombieAI> previousContacts = new();
        private HashSet<ZombieAI> currentContacts = new();
        private Vector3[] drivingRoute;
        private float[] stations, roadRemaining;
        private float progress, laneOffset;
        private int segment;

        internal bool CanCover => phase == Phase.Following || phase == Phase.Holding;
        public string RadioLine => Time.time < radioUntil ? caption : null;

        private void Start()
        {
            driver.transform.SetPositionAndRotation(controls.position, controls.rotation);
            driver.Play("Idle");
            shutterOpen = shutter.position + Vector3.up * 4.7f;
            drivingRoute = new Vector3[route.Length + 1];
            drivingRoute[0] = staging.position;
            route.CopyTo(drivingRoute, 1);
            stations = new float[drivingRoute.Length];
            roadRemaining = new float[drivingRoute.Length];
            for (int i = 0; i < drivingRoute.Length; i++)
            {
                roadRemaining[i] = destination.RoadDistanceFrom(drivingRoute[i]);
                if (i > 0) stations[i] = stations[i - 1] + Vector3.Distance(drivingRoute[i - 1], drivingRoute[i]);
            }
        }

        internal void Deploy(bool postManned)
        {
            if (phase != Phase.Standby) return;
            phase = Phase.Opening;
            garageCamera.gameObject.SetActive(true);
            Transmit(postManned ? "Checkpoint secure. Opening the motor pool. Your escort is ready."
                : "Reserve crew here. Opening the garage. We’ll cover your ride.");
            driver.CrossFadeInFixedTime("Operate", .12f);
            door.Play();
            engine.Play();
            roadNoise.Play();
        }

        private void Transmit(string line)
        {
            caption = "RADIO  •  " + line;
            radioUntil = Time.time + 6f;
            radio.PlayOneShot(radioClick);
        }

        private void Update()
        {
            if (Time.deltaTime <= 0 || phase == Phase.Standby || phase == Phase.Holding) return;
            if (phase == Phase.Opening)
            {
                if (Keyboard.current != null && Keyboard.current.digit8Key.wasPressedThisFrame)
                {
                    SkipGarageSequence();
                    return;
                }

                shutter.position = Vector3.MoveTowards(shutter.position, shutterOpen, 2f * Time.deltaTime);
                if (shutter.position != shutterOpen) return;
                Vector3 step = driverSeat.position - truck.right * 1.25f;
                step.y = truck.position.y;
                Vector3 walk = step - driver.transform.position;
                if (walk.sqrMagnitude > .02f)
                {
                    if (!driver.GetCurrentAnimatorStateInfo(0).IsName("Walk") && !driver.IsInTransition(0))
                        driver.CrossFadeInFixedTime("Walk", .12f);
                    driver.transform.rotation = Quaternion.LookRotation(walk);
                    driver.transform.position = Vector3.MoveTowards(driver.transform.position, step, 2f * Time.deltaTime);
                    return;
                }
                driver.transform.SetPositionAndRotation(driverSeat.position, driverSeat.rotation);
                driver.Play("Driving");
                phase = Phase.Staging;
                return;
            }

            if (phase == Phase.Staging)
            {
                if (Vector3.Distance(truck.position, staging.position) < 8f || rider.IsMounted)
                    garageCamera.gameObject.SetActive(false);
                if (Move(staging.position, 3f)) phase = Phase.Following;
                return;
            }

            DriveRoute();
            if (progress < stations[stations.Length - 1] || Mathf.Abs(laneOffset) > .01f)
                return;

            phase = Phase.Holding;
            roadNoise.Stop();
            engine.pitch = .72f;
            gunner.transform.SetPositionAndRotation(guardPost.position, guardPost.rotation);
            attackers.SetActive(true);
            Transmit("We’ll hold them here. Get the ammunition to camp.");
        }

        private void SkipGarageSequence()
        {
            shutter.position = shutterOpen;
            driver.transform.SetPositionAndRotation(driverSeat.position, driverSeat.rotation);
            driver.Play("Driving");
            garageCamera.gameObject.SetActive(false);
            phase = Phase.Staging;
        }

        private void OnDisable()
        {
            if (garageCamera != null) garageCamera.gameObject.SetActive(false);
        }

        private bool Move(Vector3 goal, float pace)
        {
            Vector3 delta = goal - truck.position;
            if (delta.sqrMagnitude < .001f) return true;
            if (pace <= .01f) return false;
            truck.rotation = Quaternion.RotateTowards(truck.rotation, Quaternion.LookRotation(delta), 95f * Time.deltaTime);
            truck.position = Vector3.MoveTowards(truck.position, goal, pace * Time.deltaTime);
            return truck.position == goal;
        }

        private void DriveRoute()
        {
            if (Time.time >= nextProjection)
            {
                nextProjection = Time.time + .1f;
                bikeRemaining = destination.RoadDistanceFrom(motorcycle.transform.position);
            }

            Vector3 center = SampleRoute(progress, out Vector3 forward);
            Vector3 ahead = SampleRoute(progress + 14f, out Vector3 aheadForward);
            Quaternion heading = Quaternion.LookRotation(forward);
            Vector3 right = heading * Vector3.right;
            float flank = (flankSide < 0 ? -1f : 1f) * flankOffset;
            float lead = (flankSide < 0 ? -1f : 1f) * leadOffset;
            bool straight = progress > 20f && stations[stations.Length - 1] - progress > 35f
                && Vector3.Dot(forward, aheadForward) > .99f
                && Vector3.Angle(forward, ahead - center) < 4f;
            bool flankClear = straight
                && !PathBlocked(center, center + right * flank, heading)
                && !PathBlocked(center + right * flank, ahead + right * flank, heading);
            bool canFlank = flankClear && formation == EscortFormation.Flank;

            // The lead lane is checked over the next 10m so it can follow a bend instead of
            // only existing on dead-straight road. Pick the widest clear offset: street lights
            // and roadside props overhang this route, so a fixed 3m lane would clip them.
            Vector3 laneAhead = SampleRoute(progress + 10f, out Vector3 laneForward);
            Vector3 laneRight = Quaternion.LookRotation(laneForward) * Vector3.right;
            float leadTarget = 0f;
            if (formation == EscortFormation.Lead
                && progress > 20f && stations[stations.Length - 1] - progress > 25f)
            {
                float side = Mathf.Sign(lead);
                for (float magnitude = leadOffset; magnitude >= 1f; magnitude -= .5f)
                {
                    float candidate = side * magnitude;
                    if (!PathBlocked(center, center + right * candidate, heading)
                        && !PathBlocked(center + right * candidate, laneAhead + laneRight * candidate, heading))
                    {
                        leadTarget = candidate;
                        break;
                    }
                }
            }

            // Lead keeps the truck ahead of the rider so the convoy, its gunner and the ramming
            // are in view. On bends it closes the gap to 7m but never falls behind.
            float gap;
            if (formation == EscortFormation.Lead)
                gap = -(straight ? leadDistance : Mathf.Max(7f, leadDistance * .6f));
            else if (canFlank)
                gap = -formationLead;
            else
                gap = 18f;
            float fraction = Mathf.InverseLerp(stations[segment], stations[segment + 1], progress);
            float truckRemaining = Mathf.Lerp(roadRemaining[segment], roadRemaining[segment + 1], fraction);
            bool pastTurnout = bikeRemaining < roadRemaining[roadRemaining.Length - 1] - 20f;
            bool ridingForward = rider.MountedMotorcycle == motorcycle && motorcycle.ForwardSpeed > .5f;
            float gapError = truckRemaining - bikeRemaining - gap;
            float desired = ridingForward || pastTurnout
                ? Mathf.Clamp(motorcycle.ForwardSpeed + gapError * 1.4f, 0f, CatchupSpeed)
                : 0f;
            if (!straight)
                desired = Mathf.Min(desired, 17f);
            speed = Mathf.MoveTowards(speed, desired, (desired < speed ? 25f : 8f) * Time.deltaTime);
            if (desired == 0f && !pastTurnout)
                speed = 0f;

            float nextProgress = Mathf.Min(progress + speed * Time.deltaTime, stations[stations.Length - 1]);
            Vector3 nextCenter = SampleRoute(nextProgress, out Vector3 nextForward);
            float nextOffset = Mathf.MoveTowards(laneOffset, canFlank ? flank : leadTarget, (1f + .16f * speed) * Time.deltaTime);
            Vector3 next = nextCenter + Vector3.Cross(Vector3.up, nextForward) * nextOffset;
            if (nextProgress > progress || (pastTurnout && !Mathf.Approximately(nextOffset, laneOffset)))
            {
                if (!CanMoveTo(next, heading))
                {
                    speed = 0f;
                    // A roadside obstacle can block forward motion before the merge finishes.
                    // Finish the merge in place, or return to the authored lane if necessary.
                    float preferredOffset = canFlank ? flank : leadTarget;
                    if (!TryShiftLane(center, right, heading, preferredOffset) && preferredOffset != 0f)
                        TryShiftLane(center, right, heading, 0f);
                }
                else
                {
                    RamZombies(next, heading);
                    truck.position = next;
                    Vector3 steering = SampleRoute(nextProgress + 4f, out _) - nextCenter;
                    if (steering.sqrMagnitude > .01f)
                        truck.rotation = Quaternion.RotateTowards(truck.rotation, Quaternion.LookRotation(steering), 120f * Time.deltaTime);
                    progress = nextProgress;
                    laneOffset = nextOffset;
                    while (segment < stations.Length - 2 && progress >= stations[segment + 1])
                        segment++;
                }
            }
            engine.pitch = .72f + speed * .021f;
            roadNoise.volume = Mathf.Lerp(0f, .20f, speed / 28f);
        }

        private Vector3 SampleRoute(float station, out Vector3 forward)
        {
            int index = segment;
            while (index < stations.Length - 2 && station >= stations[index + 1])
                index++;
            Vector3 start = drivingRoute[index];
            Vector3 end = drivingRoute[index + 1];
            forward = (end - start).normalized;
            return Vector3.Lerp(start, end, Mathf.InverseLerp(stations[index], stations[index + 1], station));
        }

        private bool PathBlocked(Vector3 start, Vector3 end, Quaternion heading)
        {
            // Sweep horizontally at cab height. end may sit on the ground plane (lateral
            // slides), so flattening the path keeps the cast from dipping into the terrain.
            Vector3 path = end - start;
            path.y = 0f;
            float distance = path.magnitude;
            if (distance < .001f)
                return false;

            int count = Physics.BoxCastNonAlloc(start + Vector3.up * 1.45f, Hull,
                path / distance, sweepHits, heading, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider obstacle = sweepHits[i].collider;
                // The rider and the motorcycle are checked separately against the swept footprint.
                if (obstacle.transform.IsChildOf(truck) || obstacle.transform.IsChildOf(motorcycle.transform)
                    || obstacle.transform.IsChildOf(rider.transform))
                    continue;
                if (obstacle.GetComponentInParent<ZombieAI>() == null)
                    return true;
            }

            return false;
        }

        private bool CanMoveTo(Vector3 next, Quaternion heading) =>
            !PathBlocked(truck.position, next, heading)
            && !InTruckPath(rider.transform.position, truck.position, next, heading)
            && !InTruckPath(motorcycle.transform.position, truck.position, next, heading);

        private bool TryShiftLane(Vector3 center, Vector3 right, Quaternion heading, float target)
        {
            float offset = Mathf.MoveTowards(laneOffset, target, 4.5f * Time.deltaTime);
            if (Mathf.Approximately(offset, laneOffset))
                return false;

            Vector3 next = center + right * offset;
            if (!CanMoveTo(next, heading))
                return false;

            truck.position = next;
            laneOffset = offset;
            previousContacts.Clear();
            return true;
        }

        private static bool InTruckPath(Vector3 point, Vector3 start, Vector3 end, Quaternion heading)
        {
            Quaternion inverse = Quaternion.Inverse(heading);
            Vector3 origin = inverse * (point - start);
            Vector3 destination = inverse * (point - end);
            // Include the width swept during lane changes as well as the destination footprint.
            return Mathf.Abs(origin.y) < 2f
                && Mathf.Min(origin.x, destination.x) < 2.15f && Mathf.Max(origin.x, destination.x) > -2.15f
                && Mathf.Min(origin.z, destination.z) < 4.6f && Mathf.Max(origin.z, destination.z) > -3.3f;
        }

        private void RamZombies(Vector3 next, Quaternion heading)
        {
            Vector3 path = next - truck.position;
            Vector3 nose = truck.position + heading * new Vector3(0f, 1.15f, 2.45f);
            currentContacts.Clear();
            int count = Physics.OverlapBoxNonAlloc(nose, Bumper, nearby, heading,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                RecordContact(nearby[i]);
            count = Physics.BoxCastNonAlloc(nose, Bumper, path.normalized, sweepHits, heading,
                path.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                RecordContact(sweepHits[i].collider);

            bool hit = false;
            if (speed >= RamSpeed && Vector3.Dot(path, heading * Vector3.forward) > 0f)
            {
                foreach (ZombieAI zombie in currentContacts)
                {
                    if (previousContacts.Contains(zombie)) continue;
                    zombie.TakeDamage(75, nose);
                    hit = true;
                }
            }
            if (hit) speed *= .62f;
            (previousContacts, currentContacts) = (currentContacts, previousContacts);
        }

        private void RecordContact(Collider collider)
        {
            var zombie = collider.GetComponentInParent<ZombieAI>();
            if (zombie != null && zombie.State != ZombieState.Dead)
                currentContacts.Add(zombie);
        }

        internal bool CanTarget(ZombieAI target) => target.State != ZombieState.Dead
            && (phase != Phase.Holding || target.transform.IsChildOf(attackers.transform));

        internal ZombieAI FindTarget(SurvivorDefender soldier)
        {
            int count = Physics.OverlapSphereNonAlloc(soldier.transform.position, 25f, nearby,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            ZombieAI closest = null;
            float best = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var zombie = nearby[i].GetComponentInParent<ZombieAI>();
                if (zombie == null || !CanTarget(zombie)) continue;
                Vector3 priority = phase == Phase.Holding ? soldier.transform.position : rider.transform.position;
                float distance = (zombie.transform.position - priority).sqrMagnitude;
                if (distance < best && soldier.HasShot(zombie))
                {
                    closest = zombie;
                    best = distance;
                }
            }
            return closest;
        }

        internal bool RiderInLine(Vector3 origin, Vector3 path)
        {
            Vector3 offset = rider.transform.position + Vector3.up * .95f - origin;
            float t = Mathf.Clamp01(Vector3.Dot(offset, path) / Mathf.Max(.001f, path.sqrMagnitude));
            return (offset - t * path).sqrMagnitude < 1f;
        }
    }
}
