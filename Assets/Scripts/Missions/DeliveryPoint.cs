using UnityEngine;

namespace LastDelivery.Missions
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DeliveryPoint : MonoBehaviour
    {
        [SerializeField] private Transform cargoDropOff;

        [Tooltip("Road centerline in world space, ordered from the safehouse to the delivery zone.")]
        [SerializeField] private Vector3[] roadCenterline = System.Array.Empty<Vector3>();

        private BoxCollider zone;
        private float[] remainingDistance;

        public Transform CargoDropOff => cargoDropOff;

        private void Awake()
        {
            zone = GetComponent<BoxCollider>();
            remainingDistance = new float[roadCenterline.Length];
            for (int i = roadCenterline.Length - 2; i >= 0; i--)
                remainingDistance[i] = remainingDistance[i + 1] + Vector3.Distance(roadCenterline[i], roadCenterline[i + 1]);
        }

        public float RoadDistanceFrom(Vector3 position)
        {
            if (roadCenterline.Length < 2)
                return Vector3.Distance(position, transform.position);

            float closest = float.PositiveInfinity;
            float remaining = 0f;
            for (int i = 0; i < roadCenterline.Length - 1; i++)
            {
                Vector3 start = roadCenterline[i];
                Vector3 segment = roadCenterline[i + 1] - start;
                float fraction = Mathf.Clamp01(Vector3.Dot(position - start, segment) / Mathf.Max(segment.sqrMagnitude, 0.0001f));
                float offset = (position - (start + fraction * segment)).sqrMagnitude;
                if (offset >= closest)
                    continue;

                closest = offset;
                remaining = Mathf.Lerp(remainingDistance[i], remainingDistance[i + 1], fraction);
            }

            return remaining;
        }

        public bool Contains(Vector3 position)
        {
            if (!isActiveAndEnabled || !zone.enabled)
                return false;

            // Check position directly because the rider's collider is disabled while mounted.
            Vector3 offset = zone.transform.InverseTransformPoint(position) - zone.center;
            Vector3 extents = zone.size * 0.5f;
            return Mathf.Abs(offset.x) <= extents.x && Mathf.Abs(offset.y) <= extents.y
                && Mathf.Abs(offset.z) <= extents.z;
        }
    }
}
