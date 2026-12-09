using LastDelivery.Combat;
using LastDelivery.Player;
using LastDelivery.Missions;
using LastDelivery.Vehicles;
using UnityEngine;
using UnityEngine.AI;

namespace LastDelivery.Zombies
{
    public enum ZombieState
    {
        Idle,
        DetectPlayer,
        ChasePlayer,
        AttackPlayer,
        Dead
    }

    public enum ZombieVariant
    {
        Walker,
        Runner,
        Brute,
        Crawler
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider))]
    public sealed class ZombieAI : MonoBehaviour, IDamageable
    {
        [SerializeField] private Animator animator;
        [SerializeField] private AudioSource voice;
        [SerializeField] private AudioClip groan;
        [SerializeField] private AudioClip alternateGroan;
        [SerializeField] private AudioClip attackVoice;
        [SerializeField] private AudioClip meleeImpact;
        [SerializeField] private ZombieVariant variant;
        [SerializeField] private BoxCollider campShelter;
        [SerializeField] private BoxCollider combatArea;
        [SerializeField, Min(1)] private int maximumHealth = 75;
        [SerializeField, Min(0.1f)] private float sightRange = 12f;
        [SerializeField] private LayerMask sightOccluders = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0.1f)] private float meleeRange = 1.4f;
        [SerializeField, Min(1)] private int meleeDamage = 12;
        [SerializeField, Min(0f)] private float alertDelay = 0.25f;
        [SerializeField, Min(0.1f)] private float searchDuration = 8f;
        [SerializeField, Min(0.1f)] private float eyeHeight = 1.2f;
        [SerializeField, Min(0.05f)] private float windup = 0.36f;
        [SerializeField, Min(0.05f)] private float attackRecovery = 0.59f;
        [SerializeField, Min(0.05f)] private float staggerDuration = 0.5f;
        [SerializeField, Min(1f)] private float pursuitRadius = 48f;

        private const float SenseInterval = 0.15f;
        private const float MountedReachBonus = 0.4f;
        private const float StrikeFacingDot = 0.52f;
        private const float MotorHearingMinKph = 6f;

        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        private static readonly int Punch = Animator.StringToHash("Base Layer.Attack");
        private static readonly int Hit = Animator.StringToHash("Base Layer.Hit");
        private static readonly int Death = Animator.StringToHash("Base Layer.Death");

        private readonly RaycastHit[] sightHits = new RaycastHit[8];
        private NavMeshAgent agent;
        private Collider[] hitColliders;
        private PlayerHealth player;
        private PlayerMotorcycleRider rider;
        private MilitaryCheckpoint checkpoint;
        [SerializeField] private SurvivorDefender rearGuard;
        private SurvivorDefender defender;
        private bool tookCoverFire;
        private bool requiresPlayerFinish;
        private Vector3 home;
        private Vector3 approachOffset;
        private bool returning;
        private bool started;
        private float squaredPursuitRadius;
        private Vector3 lastKnownPosition;
        private float nextSenseAt;
        private float nextGroanAt;
        private float reactAt;
        private float forgetAt;
        private float strikeAt;
        private float attackEndsAt;
        private float recoverAt;
        private bool seesPlayer;
        private bool strikePending;
        private int currentAnimation;

        public ZombieVariant Variant => variant;
        public int CurrentHealth { get; private set; }
        public ZombieState State { get; private set; }

        private bool IsTargetAlive => defender != null ? defender.IsAlive : HasLivingPlayer;
        private bool HasLivingPlayer => player != null && player.isActiveAndEnabled && player.IsAlive;
        private Transform Motorcycle => defender == null && rider != null && rider.IsMounted ? rider.MountedMotorcycle.transform : null;
        private Vector3 TargetPosition => defender != null ? defender.transform.position
            : Motorcycle != null ? Motorcycle.position : player.transform.position;
        private Transform TargetTransform => defender != null ? defender.transform : player.transform;
        private float AttackReach => meleeRange + (Motorcycle != null ? MountedReachBonus : 0f);
        private bool CanNavigate => agent != null && agent.enabled && agent.isOnNavMesh;

        private void Awake()
        {
            checkpoint = GetComponentInParent<MilitaryCheckpoint>();
            agent = GetComponent<NavMeshAgent>();
            hitColliders = GetComponentsInChildren<Collider>();
            CurrentHealth = maximumHealth;
            home = transform.position;
            squaredPursuitRadius = pursuitRadius * pursuitRadius;
            float angle = Mathf.Repeat(home.x * 1.13f + home.z * 2.39f, Mathf.PI * 2f);
            approachOffset = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
            agent.avoidancePriority = 30 + Mathf.RoundToInt(angle * 6f);
            nextSenseAt = Time.time + angle * (SenseInterval / (Mathf.PI * 2f));
        }

        private void OnEnable()
        {
            CombatNoise.Emitted += HearNoise;
            if (started)
                ConfigureMotorcycleContacts();
        }

        private void Start()
        {
            started = true;
            ConfigureMotorcycleContacts();
        }

        private void ConfigureMotorcycleContacts()
        {
            if (variant == ZombieVariant.Brute)
                return;

            // Light zombies can still hit a slow rider. A contact with their capsule should not stop the bike.
            foreach (var motorcycle in MotorcycleMount.Active)
            {
                var chassis = motorcycle.GetComponent<Rigidbody>();
                foreach (var bikeCollider in motorcycle.GetComponentsInChildren<Collider>())
                {
                    if (!bikeCollider.enabled || bikeCollider is WheelCollider || bikeCollider.isTrigger
                        || bikeCollider.attachedRigidbody != chassis)
                        continue;

                    foreach (var hitCollider in hitColliders)
                        if (hitCollider.enabled)
                            Physics.IgnoreCollision(hitCollider, bikeCollider);
                }
            }
        }

        private void OnDisable()
        {
            CombatNoise.Emitted -= HearNoise;
            if (CanNavigate)
                agent.ResetPath();
        }

        private void Update()
        {
            if (Time.timeScale == 0f || State == ZombieState.Dead)
                return;

            float now = Time.time;
            if (State == ZombieState.ChasePlayer && now >= nextGroanAt && IsTargetAlive
                && (TargetPosition - transform.position).sqrMagnitude < 324f)
                PlayGroan(now);
            if (now >= nextSenseAt)
            {
                nextSenseAt = now + SenseInterval;
                SensePlayer(now);
            }

            if (now < recoverAt)
                return;

            if (State == ZombieState.AttackPlayer)
            {
                UpdateAttack(now);
                return;
            }

            if (State == ZombieState.Idle)
            {
                AnimateTravel();
                return;
            }

            if (now >= forgetAt || (!IsTargetAlive && player != null)
                || (IsTargetAlive && !CanEngageAt(TargetPosition)))
            {
                GoIdle();
                return;
            }

            if (State == ZombieState.DetectPlayer && now < reactAt)
            {
                TurnToward(lastKnownPosition);
                Animate(Idle);
                return;
            }

            if (State == ZombieState.DetectPlayer)
                State = ZombieState.ChasePlayer;

            if (InMeleeRange() && HasClearSight())
            {
                BeginAttack(now);
                return;
            }

            AnimateTravel();
        }

        private void SensePlayer(float now)
        {
            if (player == null || !player.isActiveAndEnabled)
            {
                player = FindAnyObjectByType<PlayerHealth>();
                rider = player != null ? player.GetComponent<PlayerMotorcycleRider>() : null;
            }

            if (State != ZombieState.AttackPlayer)
                SelectDefender();

            seesPlayer = false;
            if (IsTargetAlive)
            {
                Vector3 target = TargetPosition;
                if ((target - home).sqrMagnitude <= squaredPursuitRadius && CanEngageAt(target))
                {
                    float distance = (target - transform.position).sqrMagnitude;
                    seesPlayer = distance <= sightRange * sightRange && HasClearSight();
                    bool hearsMotorcycle = variant == ZombieVariant.Runner && Motorcycle != null
                        && rider.MountedMotorcycle.SpeedInKph >= MotorHearingMinKph
                        && distance <= sightRange * sightRange * 0.64f;
                    if (seesPlayer || hearsMotorcycle)
                        RememberPosition(target, now);
                }
            }

            if (State is ZombieState.Idle or ZombieState.AttackPlayer || now < recoverAt || now < reactAt)
                return;

            Vector3 destination = lastKnownPosition;
            if (seesPlayer && (Motorcycle == null || rider.MountedMotorcycle.SpeedInKph < 9f))
            {
                // Spread pursuers around a slow target so the first arrival does not block the group.
                Vector3 flank = destination + approachOffset * Mathf.Max(0.5f, AttackReach - 0.46f);
                if (CanEngageAt(flank) && Navigate(flank, 0.65f))
                    return;
            }

            Navigate(destination, 2f);
        }

        private void SelectDefender()
        {
            if (rearGuard != null)
            {
                defender = rearGuard.IsAlive ? rearGuard : null;
                return;
            }

            if (checkpoint == null)
                return;

            defender = null;
            float closest = HasLivingPlayer && CanEngageAt(TargetPosition)
                ? (TargetPosition - transform.position).sqrMagnitude : sightRange * sightRange;
            foreach (var candidate in checkpoint.Defenders)
            {
                if (candidate == null || !candidate.IsAlive)
                    continue;

                float distance = (candidate.transform.position - transform.position).sqrMagnitude * 1.15f;
                if (distance >= closest)
                    continue;

                var previous = defender;
                defender = candidate;
                if (HasClearSight())
                    closest = distance;
                else
                    defender = previous;
            }
        }

        private bool CanEngageAt(Vector3 position) =>
            (campShelter == null || !campShelter.bounds.Contains(position))
            && (combatArea == null || combatArea.bounds.Contains(position));

        private void HearNoise(Vector3 position, float radius)
        {
            if (State == ZombieState.Dead || seesPlayer || radius <= 0f || !CanEngageAt(position)
                || (position - home).sqrMagnitude > squaredPursuitRadius
                || (position - transform.position).sqrMagnitude > radius * radius)
                return;

            RememberPosition(position, Time.time);
        }

        private void RememberPosition(Vector3 position, float now)
        {
            lastKnownPosition = position;
            forgetAt = now + searchDuration;
            if (State == ZombieState.Idle)
            {
                StopMoving();
                returning = false;
                State = ZombieState.DetectPlayer;
                reactAt = now + alertDelay;
                PlayGroan(now);
            }
        }

        private bool HasClearSight()
        {
            Vector3 eye = transform.position + Vector3.up * eyeHeight;
            Transform bike = Motorcycle;
            Vector3 toPlayer = TargetTransform.position + Vector3.up * 0.95f - eye;
            float distance = toPlayer.magnitude;
            if (distance < 0.01f)
                return true;

            var ray = new Ray(eye, toPlayer / distance);
            var hits = sightHits;
            int count = Physics.RaycastNonAlloc(ray, hits, distance, sightOccluders, QueryTriggerInteraction.Ignore);
            if (count == hits.Length)
            {
                hits = Physics.RaycastAll(ray, distance, sightOccluders, QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i].collider;
                if (!hit.transform.IsChildOf(TargetTransform) && !hit.transform.IsChildOf(transform)
                    && (bike == null || !hit.transform.IsChildOf(bike))
                    && hit.GetComponentInParent<ZombieAI>() == null)
                    return false;
            }

            return true;
        }

        private bool InMeleeRange()
        {
            if (!IsTargetAlive)
                return false;

            Vector3 target = TargetPosition;
            if (!CanEngageAt(target))
                return false;

            Vector3 offset = target - transform.position;
            if (Mathf.Abs(offset.y) > 1.1f)
                return false;

            offset.y = 0f;
            return offset.sqrMagnitude <= AttackReach * AttackReach;
        }

        private void PlayGroan(float now)
        {
            nextGroanAt = now + Random.Range(3.2f, 6f);
            AudioClip call = alternateGroan != null && Random.value < .5f ? alternateGroan : groan;
            PlayVoice(call, 0.68f);
        }

        private void PlayVoice(AudioClip clip, float volume)
        {
            if (voice == null || clip == null)
                return;

            float basePitch = variant == ZombieVariant.Runner ? 1.12f : variant == ZombieVariant.Brute ? .82f : .97f;
            voice.pitch = basePitch * Random.Range(.93f, 1.08f);
            voice.PlayOneShot(clip, volume);
        }

        private void BeginAttack(float now)
        {
            State = ZombieState.AttackPlayer;
            StopMoving();
            strikePending = true;
            strikeAt = now + windup;
            attackEndsAt = strikeAt + attackRecovery;
            TurnToward(TargetPosition);
            Animate(Punch, restart: true);
            PlayVoice(attackVoice, 0.78f);
        }

        private void UpdateAttack(float now)
        {
            if (IsTargetAlive && now < strikeAt - windup * 0.35f)
                TurnToward(TargetPosition);

            if (strikePending && now >= strikeAt)
            {
                strikePending = false;
                if (InMeleeRange() && FacingTarget() && HasClearSight())
                {
                    if (voice != null && meleeImpact != null)
                        voice.PlayOneShot(meleeImpact, 0.65f);
                    if (defender != null)
                        defender.TakeZombieDamage(meleeDamage);
                    else
                        player.TakeDamage(meleeDamage, player.transform.position);
                }
            }

            if (now < attackEndsAt)
                return;

            if (IsTargetAlive && now < forgetAt)
                State = ZombieState.ChasePlayer;
            else
                GoIdle();
        }

        private bool FacingTarget()
        {
            Vector3 direction = TargetPosition - transform.position;
            direction.y = 0f;
            return direction.sqrMagnitude < 0.04f || Vector3.Dot(transform.forward, direction.normalized) >= StrikeFacingDot;
        }

        internal bool CanReceiveCoverFire => !tookCoverFire && CurrentHealth > 1 && State != ZombieState.Dead;
        internal bool CanTakeEscortDamage => State != ZombieState.Dead && (!requiresPlayerFinish || CurrentHealth > 1);

        internal void RequirePlayerFinish() => requiresPlayerFinish = true;

        internal void TakeEscortDamage(int damage, Vector3 point)
        {
            if (requiresPlayerFinish)
                damage = Mathf.Min(damage, CurrentHealth - 1);
            TakeDamage(damage, point);
        }

        internal void ReceiveCoverFire()
        {
            if (!CanReceiveCoverFire)
                return;

            tookCoverFire = true;
            TakeDamage(Mathf.Min(25, CurrentHealth - 1), transform.position);
        }

        public void TakeDamage(int damage, Vector3 point)
        {
            if (damage <= 0 || State == ZombieState.Dead)
                return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            strikePending = false;
            StopMoving();

            if (CurrentHealth == 0)
            {
                State = ZombieState.Dead;
                agent.enabled = false;
                foreach (Collider hitCollider in hitColliders)
                    hitCollider.enabled = false;
                Animate(Death);
                return;
            }

            if (State == ZombieState.AttackPlayer)
                State = ZombieState.ChasePlayer;

            if (State == ZombieState.Idle && IsTargetAlive && CanEngageAt(TargetPosition))
                RememberPosition(TargetPosition, Time.time);

            recoverAt = Time.time + staggerDuration;
            Animate(Hit, restart: true);
        }

        private bool Navigate(Vector3 position, float sampleRadius)
        {
            if (!CanNavigate)
                return false;

            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            return NavMesh.SamplePosition(position, out NavMeshHit hit, sampleRadius, filter)
                && agent.SetDestination(hit.position);
        }

        private void GoIdle()
        {
            State = ZombieState.Idle;
            seesPlayer = false;
            StopMoving();
            returning = Navigate(home, 1f);
        }

        private void AnimateTravel()
        {
            if (returning && CanNavigate && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                returning = false;
                StopMoving();
            }

            Animate(CanNavigate && agent.velocity.sqrMagnitude > 0.04f ? Walk : Idle);
        }

        private void StopMoving()
        {
            if (CanNavigate)
                agent.ResetPath();
        }

        private void TurnToward(Vector3 position)
        {
            Vector3 direction = position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction),
                    agent.angularSpeed * Time.deltaTime);
        }

        private void Animate(int animation, bool restart = false)
        {
            if (animator == null || (!restart && currentAnimation == animation))
                return;

            currentAnimation = animation;
            animator.CrossFadeInFixedTime(animation, 0.08f, 0, 0f);
        }
    }
}
