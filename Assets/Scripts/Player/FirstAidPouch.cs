using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Player
{
    [RequireComponent(typeof(PlayerHealth), typeof(PlayerInput), typeof(PlayerMotorcycleRider))]
    public sealed class FirstAidPouch : MonoBehaviour
    {
        private const int KitHealing = 25;
        private PlayerHealth health;
        private PlayerMotorcycleRider rider;
        private InputAction useKit;

        public bool HasKit { get; private set; }
        public string Binding => useKit?.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions) ?? "H";

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            rider = GetComponent<PlayerMotorcycleRider>();
        }

        private void Start() => useKit = GetComponent<PlayerInput>().actions.FindAction("Player/UseFirstAid");

        private void Update()
        {
            if (Time.timeScale == 0f || !HasKit || !health.IsAlive || health.CurrentHealth >= health.MaximumHealth
                || rider.IsMounted || useKit?.WasPressedThisFrame() != true)
                return;

            HasKit = false;
            health.RestoreHealth(KitHealing);
        }

        internal void StoreKit() => HasKit = true;
    }
}
