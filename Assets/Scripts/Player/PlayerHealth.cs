using LastDelivery.Combat;
using UnityEngine;

namespace LastDelivery.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maximumHealth = 100;

        public int CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0;

        private void Awake()
        {
            CurrentHealth = maximumHealth;
        }

        public void TakeDamage(int damage, Vector3 point)
        {
            if (damage > 0)
                CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        }
    }
}
