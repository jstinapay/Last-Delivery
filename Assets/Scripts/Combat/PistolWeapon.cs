using UnityEngine;

namespace LastDelivery.Combat
{
    public sealed class PistolWeapon : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private GameObject muzzleFlash;
        [SerializeField] private AudioSource shotSource;
        [SerializeField] private AudioClip shotSound;
        [SerializeField, Min(1)] private int magazineCapacity = 8;
        [SerializeField, Min(0)] private int startingReserve = 24;
        [SerializeField, Min(1)] private int damage = 25;
        [SerializeField, Min(1f)] private float range = 55f;
        [SerializeField, Min(0.05f)] private float shotInterval = 0.24f;
        [SerializeField, Min(0.1f)] private float reloadDuration = 1.4f;
        [SerializeField] private LayerMask hitLayers = Physics.DefaultRaycastLayers;

        private const float FlashDuration = 0.05f;
        private const float ShotNoiseRadius = 24f;
        private const float ImpactNoiseRadius = 6f;
        private readonly RaycastHit[] sightHits = new RaycastHit[16];
        private float nextShotAt;
        private float reloadEndsAt;
        private float flashEndsAt;

        public int RoundsInMagazine { get; private set; }
        public int ReserveRounds { get; private set; }
        public bool IsReloading { get; private set; }
        public float ReloadDuration => reloadDuration;
        public Transform Muzzle => muzzle;

        private void Awake()
        {
            RoundsInMagazine = magazineCapacity;
            ReserveRounds = startingReserve;
            muzzleFlash.SetActive(false);
        }

        private void Update()
        {
            if (IsReloading && Time.time >= reloadEndsAt)
            {
                int rounds = Mathf.Min(magazineCapacity - RoundsInMagazine, ReserveRounds);
                RoundsInMagazine += rounds;
                ReserveRounds -= rounds;
                IsReloading = false;
            }

            if (muzzleFlash.activeSelf && Time.time >= flashEndsAt)
                muzzleFlash.SetActive(false);
        }

        public bool TryReload()
        {
            if (IsReloading || ReserveRounds == 0 || RoundsInMagazine == magazineCapacity)
                return false;

            IsReloading = true;
            reloadEndsAt = Time.time + reloadDuration;
            return true;
        }

        public Vector3 AimPoint(Ray sightLine, Transform owner, Transform motorcycle)
        {
            return TryGetHit(sightLine, range, owner, motorcycle, out var hit)
                ? hit.point : sightLine.GetPoint(range);
        }

        public bool TryFire(Vector3 aimPoint, Vector3 viewForward, float spreadDegrees, Transform owner, Transform motorcycle)
        {
            if (IsReloading || RoundsInMagazine == 0 || Time.time < nextShotAt)
                return false;

            RoundsInMagazine--;
            nextShotAt = Time.time + shotInterval;
            flashEndsAt = Time.time + FlashDuration;
            muzzleFlash.SetActive(true);
            shotSource.PlayOneShot(shotSound);
            CombatNoise.Emit(muzzle.position, ShotNoiseRadius);

            Vector3 barrel = muzzle.position - transform.position;
            if (!TryGetHit(new Ray(transform.position, barrel.normalized), barrel.magnitude, owner, motorcycle, out var hit))
            {
                Vector3 aim = (aimPoint - muzzle.position).normalized;
                if (Vector3.Dot(aim, viewForward) <= 0f)
                    aim = viewForward;

                Quaternion basis = Quaternion.LookRotation(aim);
                Vector2 dispersion = Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
                Vector3 direction = basis * new Vector3(dispersion.x, dispersion.y, 1f).normalized;
                if (!TryGetHit(new Ray(muzzle.position, direction), range, owner, motorcycle, out hit))
                    return true;
            }

            CombatNoise.Emit(hit.point, ImpactNoiseRadius);
            hit.collider.GetComponentInParent<IDamageable>()?.TakeDamage(damage, hit.point);
            return true;
        }

        private bool TryGetHit(Ray ray, float distance, Transform owner, Transform motorcycle, out RaycastHit closest)
        {
            int count = Physics.RaycastNonAlloc(ray, sightHits, distance, hitLayers, QueryTriggerInteraction.Ignore);
            var hits = sightHits;
            if (count == hits.Length)
            {
                hits = Physics.RaycastAll(ray, distance, hitLayers, QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            closest = default;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.distance >= nearest || hit.transform.IsChildOf(owner)
                    || (motorcycle != null && hit.transform.IsChildOf(motorcycle)))
                    continue;

                closest = hit;
                nearest = hit.distance;
            }
            return closest.collider != null;
        }

        private void OnDisable()
        {
            IsReloading = false;
            if (muzzleFlash != null)
                muzzleFlash.SetActive(false);
        }
    }
}
