using System.Collections.Generic;
using UnityEngine;

namespace LastDelivery.Combat
{
    public sealed class PistolWeapon : MonoBehaviour
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private GameObject muzzleFlash;
        [SerializeField] private AudioSource shotSource;
        [SerializeField] private AudioClip shotSound;
        [SerializeField] private AudioClip alternateShot;
        [SerializeField] private AudioClip magazineOutSound;
        [SerializeField] private AudioClip magazineInSound;
        [SerializeField, Min(1)] private int magazineCapacity = 8;
        [SerializeField, Min(0)] private int startingReserve = 24;
        [SerializeField, Min(1)] private int damage = 25;
        [SerializeField, Min(1)] private int pellets = 1;
        [SerializeField, Min(1f)] private float range = 55f;
        [SerializeField, Min(0.05f)] private float shotInterval = 0.24f;
        [SerializeField, Min(0.1f)] private float reloadDuration = 1.4f;
        [SerializeField] private LayerMask hitLayers = Physics.DefaultRaycastLayers;

        private const float FlashDuration = 0.05f;
        private const float ShotNoiseRadius = 24f;
        private const float ImpactNoiseRadius = 6f;
        private readonly RaycastHit[] sightHits = new RaycastHit[16];
        private readonly Dictionary<IDamageable, (int Damage, Vector3 Point)> hitTargets = new();
        private float nextShotAt;
        private float reloadEndsAt;
        private float flashEndsAt;

        public int RoundsInMagazine { get; private set; }
        public int ReserveRounds { get; private set; }
        public bool IsReloading { get; private set; }
        public float ReloadDuration => reloadDuration;
        internal float ReloadProgress => 1f - Mathf.Clamp01((reloadEndsAt - Time.time) / reloadDuration);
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
                if (magazineInSound != null)
                    shotSource.PlayOneShot(magazineInSound, 0.5f);
            }

            if (muzzleFlash.activeSelf && Time.time >= flashEndsAt)
                muzzleFlash.SetActive(false);
        }

        internal void AddReserveRounds(int amount) => ReserveRounds += amount;

        internal void EnsureTotalAmmunition(int minimumRounds)
        {
            ReserveRounds = Mathf.Max(ReserveRounds, minimumRounds - RoundsInMagazine);
        }

        public bool TryReload()
        {
            if (IsReloading || ReserveRounds == 0 || RoundsInMagazine == magazineCapacity)
                return false;

            IsReloading = true;
            reloadEndsAt = Time.time + reloadDuration;
            if (magazineOutSound != null)
                shotSource.PlayOneShot(magazineOutSound, 0.45f);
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
            AudioClip report = alternateShot != null && Random.value < .5f ? alternateShot : shotSound;
            if (report != null)
                shotSource.PlayOneShot(report, 0.75f);
            CombatNoise.Emit(muzzle.position, ShotNoiseRadius);

            Vector3 barrel = muzzle.position - transform.position;
            if (TryGetHit(new Ray(transform.position, barrel.normalized), barrel.magnitude, owner, motorcycle, out var obstruction))
            {
                CombatNoise.Emit(obstruction.point, ImpactNoiseRadius);
                obstruction.collider.GetComponentInParent<IDamageable>()?.TakeDamage(damage * pellets, obstruction.point);
                return true;
            }

            Vector3 aim = (aimPoint - muzzle.position).normalized;
            if (Vector3.Dot(aim, viewForward) <= 0f)
                aim = viewForward;

            Quaternion basis = Quaternion.LookRotation(aim);
            float spread = Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Vector3 firstImpact = Vector3.zero;
            bool hasImpact = false;
            hitTargets.Clear();
            for (int pellet = 0; pellet < pellets; pellet++)
            {
                Vector2 dispersion = Random.insideUnitCircle * spread;
                Vector3 direction = basis * new Vector3(dispersion.x, dispersion.y, 1f).normalized;
                if (!TryGetHit(new Ray(muzzle.position, direction), range, owner, motorcycle, out var hit))
                    continue;

                if (!hasImpact)
                {
                    firstImpact = hit.point;
                    hasImpact = true;
                }

                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null)
                {
                    hitTargets.TryGetValue(target, out var previous);
                    hitTargets[target] = (previous.Damage + damage, hit.point);
                }
            }

            if (hasImpact)
                CombatNoise.Emit(firstImpact, ImpactNoiseRadius);
            foreach (var impact in hitTargets)
                impact.Key.TakeDamage(impact.Value.Damage, impact.Value.Point);
            return true;
        }

        internal void CancelReload() => IsReloading = false;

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
            CancelReload();
            if (muzzleFlash != null)
                muzzleFlash.SetActive(false);
        }
    }
}
