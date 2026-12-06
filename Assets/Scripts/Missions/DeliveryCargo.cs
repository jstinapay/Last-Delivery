using LastDelivery.Vehicles;
using UnityEngine;

namespace LastDelivery.Missions
{
    [DisallowMultipleComponent]
    public sealed class DeliveryCargo : MonoBehaviour
    {
        [SerializeField] private MotorcycleMount motorcycle;

        public MotorcycleMount Motorcycle => motorcycle;
        public bool IsLoaded => isActiveAndEnabled && motorcycle != null && transform.IsChildOf(motorcycle.transform);

        internal void UnloadAt(Transform destination)
        {
            transform.SetParent(destination, true);
            transform.SetPositionAndRotation(destination.position, destination.rotation);
        }
    }
}
