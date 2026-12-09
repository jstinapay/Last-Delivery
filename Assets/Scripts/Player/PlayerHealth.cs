using System;
using LastDelivery.Combat;
using UnityEngine;

namespace LastDelivery.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maximumHealth = 100;

        public event Action Damaged;
        public event Action Died;

        public int MaximumHealth => Mathf.Max(1, maximumHealth);
        public int CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0;

        private void Awake()
        {
            CurrentHealth = MaximumHealth;
        }

        internal void RestoreHealth(int amount)
        {
            if (IsAlive && amount > 0)
                CurrentHealth = Mathf.Min(MaximumHealth, CurrentHealth + amount);
        }

        public void TakeDamage(int damage, Vector3 point)
        {
            if (damage <= 0 || !IsAlive)
                return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            bool fatal = !IsAlive;
            Damaged?.Invoke();

            if (fatal)
                Died?.Invoke();
        }
    }
}
