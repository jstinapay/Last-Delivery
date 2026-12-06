using UnityEngine;

namespace LastDelivery.Combat
{
    public interface IDamageable
    {
        void TakeDamage(int damage, Vector3 point);
    }
}
