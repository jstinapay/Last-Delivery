using LastDelivery.Vehicles;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Player
{
    [RequireComponent(typeof(ThirdPersonPlayerController), typeof(ThirdPersonCameraOrbit))]
    public sealed class PlayerMotorcycleRider : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera walkingCamera;
        [SerializeField, Min(0f)] private float mountRange = 1.8f;
        [SerializeField] private LayerMask obstructionLayers = Physics.DefaultRaycastLayers;
        [SerializeField] private Vector3 seatedOffset = new Vector3(0f, -0.37f, 0.13f);

        private const float GroundClearance = 0.06f;
        private const float GroundSearchDistance = 1.3f;

        private CharacterController capsule;
        private ThirdPersonPlayerController movement;
        private ThirdPersonCameraOrbit orbit;
        private InputAction interact;
        private int interactionFrame = -1;
        private MotorcycleMount motorcycle;
        private Transform previousParent;

        public bool IsMounted => motorcycle != null;
        public MotorcycleMount MountedMotorcycle => motorcycle;
        public CinemachineCamera RidingCamera => motorcycle != null ? motorcycle.RidingCamera : null;

        private void Awake()
        {
            capsule = GetComponent<CharacterController>();
            movement = GetComponent<ThirdPersonPlayerController>();
            orbit = GetComponent<ThirdPersonCameraOrbit>();
        }

        private void Start()
        {
            interact = GetComponent<PlayerInput>().actions.FindAction("Player/Interact", throwIfNotFound: true);
        }

        public string InteractBinding => interact?.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions) ?? "E";

        internal bool TryConsumeInteraction()
        {
            if (Time.timeScale == 0f || !isActiveAndEnabled || movement.IsPickingUp
                || interact == null || !interact.WasPressedThisFrame()
                || interactionFrame == Time.frameCount)
                return false;

            interactionFrame = Time.frameCount;
            return true;
        }

        private void Update()
        {
            if (!TryConsumeInteraction())
                return;

            if (motorcycle != null)
                TryDismount();
            else if (capsule.isGrounded && interact.activeControl?.device is Keyboard keyboard)
                TryMount(keyboard);
        }

        private void TryMount(Keyboard keyboard)
        {
            MotorcycleMount nearest = null;
            float nearestDistance = mountRange * mountRange;
            Vector3 eyes = transform.position + Vector3.up * capsule.center.y;

            foreach (var candidate in MotorcycleMount.Active)
            {
                Vector3 approach = candidate.Seat.position - eyes;
                float distance = approach.sqrMagnitude;
                if (!candidate.CanBoard || distance > nearestDistance || IsPathBlocked(eyes, approach, candidate))
                    continue;

                nearest = candidate;
                nearestDistance = distance;
            }

            if (nearest == null || !nearest.TryBoard(this, keyboard, walkingCamera.Priority.Value + 1))
                return;

            motorcycle = nearest;
            movement.SetRiding(true);
            orbit.enabled = false;
            capsule.enabled = false;
            previousParent = transform.parent;
            transform.SetParent(nearest.Seat, false);
            transform.SetLocalPositionAndRotation(seatedOffset, Quaternion.identity);
        }

        private bool IsPathBlocked(Vector3 from, Vector3 path, MotorcycleMount candidate)
        {
            foreach (var hit in Physics.RaycastAll(from, path.normalized, path.magnitude, obstructionLayers, QueryTriggerInteraction.Ignore))
                if (!hit.transform.IsChildOf(transform) && !hit.transform.IsChildOf(candidate.transform))
                    return true;
            return false;
        }

        private void TryDismount()
        {
            if (!motorcycle.CanExit || !TryFindExit(out Vector3 position, out Quaternion rotation))
                return;

            Dismount(position, rotation);
            movement.SetRiding(false);
            orbit.ResumeFromRide();
        }

        internal void StopOnDeath()
        {
            enabled = false;
            if (motorcycle == null)
                return;

            if (TryFindExit(out Vector3 position, out Quaternion rotation))
                Dismount(position, rotation);
            else
                motorcycle.StopDriving(this);
        }

        private bool TryFindExit(out Vector3 position, out Quaternion rotation)
        {
            Physics.SyncTransforms();
            rotation = motorcycle.Seat.rotation;
            return TryGetExit(motorcycle.DismountLeft, rotation, out position)
                || TryGetExit(motorcycle.DismountRight, rotation, out position);
        }

        private void Dismount(Vector3 position, Quaternion rotation)
        {
            var previousBike = motorcycle;
            motorcycle = null;
            transform.SetParent(previousParent, true);
            transform.SetPositionAndRotation(position, rotation);
            capsule.enabled = true;
            previousBike.Release(this);
        }

        private bool TryGetExit(Transform anchor, Quaternion rotation, out Vector3 position)
        {
            Vector3 probe = anchor.position + Vector3.up * 0.45f;
            if (!Physics.Raycast(probe, Vector3.down, out var ground, GroundSearchDistance, obstructionLayers, QueryTriggerInteraction.Ignore)
                || ground.transform.IsChildOf(motorcycle.transform)
                || Vector3.Angle(ground.normal, Vector3.up) > capsule.slopeLimit)
            {
                position = default;
                return false;
            }

            Vector3 scale = transform.lossyScale;
            float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            float halfSegment = Mathf.Max(0f, capsule.height * Mathf.Abs(scale.y) * 0.5f - radius);
            Vector3 centerOffset = rotation * Vector3.Scale(capsule.center, scale);
            position = ground.point + Vector3.up * (GroundClearance + halfSegment + radius - centerOffset.y);
            Vector3 center = position + centerOffset;
            Vector3 axis = Vector3.up * halfSegment;
            Vector3 from = motorcycle.Seat.position;
            return !IsPathBlocked(from, center - from, motorcycle)
                && !Physics.CheckCapsule(center - axis, center + axis, radius, obstructionLayers, QueryTriggerInteraction.Ignore);
        }

        private void OnDestroy()
        {
            if (motorcycle != null)
                motorcycle.Release(this);
        }
    }
}
