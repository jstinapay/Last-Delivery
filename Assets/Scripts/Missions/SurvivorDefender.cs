using LastDelivery.Zombies;
using UnityEngine;

namespace LastDelivery.Missions
{
    public sealed class SurvivorDefender : MonoBehaviour
    {
        [SerializeField] private MilitaryCheckpoint checkpoint;
        [SerializeField] private MilitaryEscort escort;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Light muzzleFlash;
        [SerializeField] private AudioSource weaponAudio;
        [SerializeField] private AudioClip shot;
        [SerializeField] private AudioClip reload;
        [SerializeField] private int health = 90;
        [SerializeField] private int magazineSize = 3;
        [SerializeField] private float fireInterval = 1.65f;
        [SerializeField, Min(0f)] private float reloadDelay = 1.45f;

        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Aim = Animator.StringToHash("Base Layer.Aim");
        private static readonly int Fire = Animator.StringToHash("Base Layer.Fire");
        private static readonly int Reload = Animator.StringToHash("Base Layer.Reload");

        private ZombieAI target;
        private float scanAt, nextShot, actionUntil, flashUntil;
        private int rounds, animation, burstRounds;
        public bool IsAlive => health > 0;
        public int ShotsFired { get; private set; }

        internal bool IsCovering(ZombieAI enemy) => IsAlive && target == enemy
            && enemy.CanReceiveCoverFire && HasShot(enemy);

        private void Awake() => rounds = magazineSize;

        internal void TakeZombieDamage(int damage)
        {
            if (!IsAlive)
                return;

            health = Mathf.Max(0, health - damage);
            if (!IsAlive)
            {
                animator.enabled = false;
                animator.transform.localPosition = new Vector3(0f, 0.17f, 0f);
                animator.transform.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            muzzleFlash.enabled = IsAlive && Time.time < flashUntil;
            if (!IsAlive || Time.time < actionUntil)
                return;

            if (!(escort != null ? escort.CanCover : checkpoint.IsFighting))
            {
                Animate(Idle);
                return;
            }

            if (rounds == 0)
            {
                rounds = magazineSize;
                burstRounds = 0;
                actionUntil = Time.time + reloadDelay;
                weaponAudio.PlayOneShot(reload, 0.45f);
                Animate(Reload, true);
                return;
            }

            if (Time.time >= scanAt)
            {
                scanAt = Time.time + 0.28f;
                target = escort != null ? escort.FindTarget(this) : checkpoint.FindCoverTarget(this);
            }

            if (target == null || (escort != null ? !escort.CanTarget(target) : !target.CanReceiveCoverFire))
            {
                burstRounds = 0;
                Animate(Idle);
                return;
            }

            Vector3 toward = target.transform.position - transform.position;
            toward.y = 0f;
            if (toward.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(toward), 360f * Time.deltaTime);

            if (animation != Aim && (escort == null || animation != Fire))
            {
                Animate(Aim);
                nextShot = Mathf.Max(nextShot, Time.time + 0.25f);
            }

            if (Time.time < nextShot || !HasShot(target))
                return;

            if (escort != null)
            {
                target.TakeEscortDamage(8, muzzle.position);
                burstRounds = (burstRounds + 1) % 3;
                nextShot = Time.time + (burstRounds == 0 ? .7f : .1f);
            }
            else
            {
                target.ReceiveCoverFire();
                nextShot = Time.time + fireInterval;
                actionUntil = Time.time + .23f;
            }
            rounds--;
            ShotsFired++;
            flashUntil = Time.time + 0.065f;
            weaponAudio.PlayOneShot(shot, 0.42f);
            Animate(Fire, true);
        }

        internal bool HasShot(ZombieAI candidate)
        {
            Vector3 path = candidate.GetComponent<CapsuleCollider>().bounds.center - muzzle.position;
            if (escort != null && escort.RiderInLine(muzzle.position, path))
                return false;

            return path.sqrMagnitude <= 27f * 27f
                && Physics.Raycast(muzzle.position, path.normalized, out var hit, path.magnitude + 0.1f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<ZombieAI>() == candidate;
        }

        private void Animate(int next, bool restart = false)
        {
            if (animation == next && !restart)
                return;

            animation = next;
            animator.CrossFadeInFixedTime(next, 0.10f, 0, 0f);
        }
    }
}
