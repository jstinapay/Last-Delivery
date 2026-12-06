using LastDelivery.Combat;
using LastDelivery.Player;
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

    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider))]
    public sealed class ZombieAI : MonoBehaviour, IDamageable
    {
        [SerializeField] private Animator animator;
        [SerializeField, Min(1)] private int maximumHealth = 75;
        [SerializeField, Min(0.1f)] private float sightRange = 12f;
        [SerializeField] private LayerMask sightOccluders = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0.1f)] private float meleeRange = 1.4f;
        [SerializeField, Min(1)] private int meleeDamage = 12;
        [SerializeField, Min(0f)] private float alertDelay = 0.25f;
        [SerializeField, Min(0.1f)] private float searchDuration = 8f;

        private const float SenseInterval = 0.15f;
        private const float StrikeDelay = 0.36f;
        private const float AttackDuration = 0.95f;
        private const float HitReactionDuration = 0.5f;

        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        private static readonly int Punch = Animator.StringToHash("Base Layer.Attack");
        private static readonly int Hit = Animator.StringToHash("Base Layer.Hit");
        private static readonly int Death = Animator.StringToHash("Base Layer.Death");

        private readonly RaycastHit[] sightHits = new RaycastHit[8];
        private NavMeshAgent agent;
        private Collider[] hitColliders;
        private PlayerHealth player;
        private Vector3 lastKnownPosition;
        private float nextSenseAt;
        private float reactAt;
        private float forgetAt;
        private float strikeAt;
        private float attackEndsAt;
        private float recoverAt;
        private bool seesPlayer;
        private bool strikePending;
        private int currentAnimation;

        public int CurrentHealth { get; private set; }
        public ZombieState State { get; private set; }

        private bool HasLivingPlayer => player != null && player.isActiveAndEnabled && player.IsAlive;
        private bool CanNavigate => agent != null && agent.enabled && agent.isOnNavMesh;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            hitColliders = GetComponentsInChildren<Collider>();
            CurrentHealth = maximumHealth;
        }

        private void OnEnable() => CombatNoise.Emitted += HearNoise;

        private void OnDisable()
        {
            CombatNoise.Emitted -= HearNoise;
            if (CanNavigate)
                agent.ResetPath();
        }

        private void Update()
        {
            if (State == ZombieState.Dead)
                return;

            float now = Time.time;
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
                Animate(Idle);
                return;
            }

            if (now >= forgetAt || (player != null && !HasLivingPlayer))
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

            if (seesPlayer)
                State = ZombieState.ChasePlayer;

            if (InMeleeRange() && HasClearSight())
            {
                BeginAttack(now);
                return;
            }

            if (CanNavigate)
                Animate(agent.velocity.sqrMagnitude > 0.04f ? Walk : Idle);
            else
                Animate(Idle);
        }

        private void SensePlayer(float now)
        {
            if (player == null || !player.isActiveAndEnabled)
                player = FindAnyObjectByType<PlayerHealth>();

            seesPlayer = HasLivingPlayer
                && (player.transform.position - transform.position).sqrMagnitude <= sightRange * sightRange
                && HasClearSight();
            if (seesPlayer)
                RememberPosition(player.transform.position, now);

            if (State is ZombieState.Idle or ZombieState.AttackPlayer || now < recoverAt || now < reactAt)
                return;

            Navigate(lastKnownPosition);
        }

        private void HearNoise(Vector3 position, float radius)
        {
            if (State == ZombieState.Dead || seesPlayer || radius <= 0f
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
                State = ZombieState.DetectPlayer;
                reactAt = now + alertDelay;
            }
        }

        private bool HasClearSight()
        {
            Vector3 eye = transform.position + Vector3.up * 1.2f;
            Vector3 toPlayer = player.transform.position + Vector3.up * 0.95f - eye;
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
                if (!hit.transform.IsChildOf(player.transform) && !hit.transform.IsChildOf(transform)
                    && !hit.TryGetComponent<ZombieAI>(out _))
                    return false;
            }

            return true;
        }

        private bool InMeleeRange()
        {
            if (!HasLivingPlayer)
                return false;

            Vector3 offset = player.transform.position - transform.position;
            if (Mathf.Abs(offset.y) > 1.1f)
                return false;

            offset.y = 0f;
            return offset.sqrMagnitude <= meleeRange * meleeRange;
        }

        private void BeginAttack(float now)
        {
            State = ZombieState.AttackPlayer;
            StopMoving();
            strikePending = true;
            strikeAt = now + StrikeDelay;
            attackEndsAt = now + AttackDuration;
            TurnToward(player.transform.position);
            Animate(Punch, restart: true);
        }

        private void UpdateAttack(float now)
        {
            if (HasLivingPlayer)
                TurnToward(player.transform.position);

            if (strikePending && now >= strikeAt)
            {
                strikePending = false;
                if (InMeleeRange() && HasClearSight())
                    player.TakeDamage(meleeDamage, player.transform.position);
            }

            if (now < attackEndsAt)
                return;

            if (HasLivingPlayer && now < forgetAt)
                State = ZombieState.ChasePlayer;
            else
                GoIdle();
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

            recoverAt = Time.time + HitReactionDuration;
            Animate(Hit, restart: true);
        }

        private void Navigate(Vector3 position)
        {
            if (!CanNavigate)
                return;

            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            if (NavMesh.SamplePosition(position, out NavMeshHit hit, 2f, filter))
                agent.SetDestination(hit.position);
        }

        private void GoIdle()
        {
            State = ZombieState.Idle;
            seesPlayer = false;
            StopMoving();
            Animate(Idle);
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
