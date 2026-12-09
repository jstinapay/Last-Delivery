using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class MotorcycleInput : MonoBehaviour
    {
        private PlayerInput playerInput;
        private InputAction drive;
        private InputAction steer;
        private InputAction handbrake;
        private InputActionMap riderActions;

        internal bool Suspended { get; set; }
        internal bool HasDriver => !Suspended && (riderActions != null || playerInput.inputIsActive);
        public float Drive => HasDriver ? drive.ReadValue<float>() : 0f;
        public float Steer => HasDriver ? steer.ReadValue<float>() : 0f;
        public bool Handbrake => HasDriver && handbrake.IsPressed();

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            if (riderActions == null)
                Bind(playerInput.actions.FindActionMap("Motorcycle", throwIfNotFound: true));
        }

        internal void BeginRiding(Keyboard keyboard)
        {
            riderActions = playerInput.actions.FindActionMap("Motorcycle", throwIfNotFound: true).Clone();
            riderActions.devices = new InputDevice[] { keyboard };
            Bind(riderActions);
            riderActions.Enable();
        }

        internal void EndRiding()
        {
            riderActions?.Dispose();
            riderActions = null;
            Bind(playerInput.actions.FindActionMap("Motorcycle", throwIfNotFound: true));
        }

        private void OnDestroy()
        {
            riderActions?.Dispose();
        }

        private void Bind(InputActionMap actions)
        {
            drive = actions.FindAction("Drive", throwIfNotFound: true);
            steer = actions.FindAction("Steer", throwIfNotFound: true);
            handbrake = actions.FindAction("Handbrake", throwIfNotFound: true);
        }
    }
}
