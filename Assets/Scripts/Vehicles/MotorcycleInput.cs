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

        public float Drive => Read(drive);
        public float Steer => Read(steer);
        public bool Handbrake => playerInput.inputIsActive && handbrake.IsPressed();

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
        }

        private void Start()
        {
            drive = playerInput.actions.FindAction("Motorcycle/Drive", throwIfNotFound: true);
            steer = playerInput.actions.FindAction("Motorcycle/Steer", throwIfNotFound: true);
            handbrake = playerInput.actions.FindAction("Motorcycle/Handbrake", throwIfNotFound: true);
        }

        private float Read(InputAction action)
        {
            return playerInput.inputIsActive ? action.ReadValue<float>() : 0f;
        }
    }
}
