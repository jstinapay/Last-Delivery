using LastDelivery.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerHealth), typeof(ThirdPersonPlayerController), typeof(PlayerInput))]
    public sealed class PlayerDeath : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private static readonly int DeathState = Animator.StringToHash("Base Layer.Death");
        private static readonly int Riding = Animator.StringToHash("Riding");

        private PlayerHealth health;
        private PlayerInput input;
        private ThirdPersonPlayerController movement;
        private ThirdPersonCameraOrbit orbit;
        private PlayerMotorcycleRider rider;
        private PlayerPistolCombat pistol;

        private void Awake()
        {
            health = GetComponent<PlayerHealth>();
            input = GetComponent<PlayerInput>();
            movement = GetComponent<ThirdPersonPlayerController>();
            TryGetComponent(out orbit);
            TryGetComponent(out rider);
            TryGetComponent(out pistol);
        }

        private void OnEnable() => health.Died += HandleDeath;

        private void OnDisable() => health.Died -= HandleDeath;

        private void HandleDeath()
        {
            if (pistol != null)
                pistol.enabled = false;
            if (rider != null)
                rider.StopOnDeath();
            if (orbit != null)
                orbit.enabled = false;

            movement.enabled = false;
            input.DeactivateInput();

            if (animator == null)
                return;

            int pistolLayer = animator.GetLayerIndex("Pistol");
            if (pistolLayer >= 0)
                animator.SetLayerWeight(pistolLayer, 0f);

            if (rider == null || !rider.IsMounted)
            {
                animator.SetBool(Riding, false);
                animator.CrossFadeInFixedTime(DeathState, 0.12f, 0, 0f);
            }
        }
    }
}
