using LastDelivery.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
    public sealed class ThirdPersonPlayerController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private Transform facing;
        [SerializeField] private Animator animator;
        [SerializeField, Min(0f)] private float walkSpeed = 2.25f;
        [SerializeField, Min(0f)] private float sprintSpeed = 4.8f;
        [SerializeField, Min(0.01f)] private float acceleration = 20f;
        [SerializeField, Min(0.01f)] private float turnSpeed = 720f;
        [SerializeField, Min(0.01f)] private float jumpHeight = 1.05f;
        [SerializeField, Min(0.01f)] private float gravity = 24f;

        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int Grounded = Animator.StringToHash("Grounded");
        private static readonly int VerticalSpeed = Animator.StringToHash("VerticalSpeed");

        private const float GroundingSpeed = -2f;
        private const float TerminalSpeed = -36f;
        private const float FootstepSpacing = 1.15f;

        private CharacterController controller;
        private InputAction move;
        private InputAction sprint;
        private InputAction jump;
        private Vector3 planarVelocity;
        private float verticalVelocity;
        private float distanceSinceFootstep;
        private Vector3 pickupStand;
        public bool FaceCamera { get; set; }
        internal bool IsPickingUp { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Start()
        {
            var actions = GetComponent<PlayerInput>().actions;
            move = actions.FindAction("Player/Move", throwIfNotFound: true);
            sprint = actions.FindAction("Player/Sprint", throwIfNotFound: true);
            jump = actions.FindAction("Player/Jump", throwIfNotFound: true);
        }

        public void SetRiding(bool riding)
        {
            StopMoving();
            facing.localRotation = Quaternion.identity;
            animator.SetBool(Grounded, true);
            animator.SetBool("Riding", riding);
            enabled = !riding;
        }

        internal void StopMoving()
        {
            planarVelocity = Vector3.zero;
            distanceSinceFootstep = 0f;
            verticalVelocity = 0f;
            animator.SetFloat(Speed, 0f);
            animator.SetFloat(VerticalSpeed, 0f);
        }

        internal bool BeginPickup(Vector3 target)
        {
            if (!isActiveAndEnabled || !controller.isGrounded || IsPickingUp)
                return false;

            Vector3 direction = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
            pickupStand = transform.position;
            if (direction.sqrMagnitude > .01f)
            {
                facing.rotation = Quaternion.LookRotation(direction);
                pickupStand += direction - direction.normalized * .55f;
            }
            StopMoving();
            FaceCamera = false;
            IsPickingUp = true;
            return true;
        }

        internal void EndPickup() => IsPickingUp = false;

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
                return;

            if (IsPickingUp)
            {
                Vector3 step = Vector3.ProjectOnPlane(pickupStand - transform.position, Vector3.up);
                if (step.sqrMagnitude > .001f)
                    controller.Move(Vector3.ClampMagnitude(step, 4.5f * deltaTime));
                return;
            }

            Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Vector3 forward = Vector3.ProjectOnPlane(cameraTarget.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = forward * input.y + right * input.x;
            bool sprinting = sprint.IsPressed();
            float targetSpeed = sprinting ? sprintSpeed : walkSpeed;
            planarVelocity = Vector3.MoveTowards(
                planarVelocity, direction * targetSpeed, acceleration * deltaTime);

            Vector3 facingDirection = FaceCamera ? forward : direction;
            if (facingDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(facingDirection);
                facing.rotation = Quaternion.RotateTowards(
                    facing.rotation, targetRotation, turnSpeed * deltaTime);
            }

            bool wasGrounded = controller.isGrounded;
            if (wasGrounded && jump.WasPressedThisFrame())
                verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            else if (wasGrounded)
                verticalVelocity = GroundingSpeed;

            float nextVerticalVelocity = Mathf.Max(verticalVelocity - gravity * deltaTime, TerminalSpeed);
            float verticalDelta = (verticalVelocity + nextVerticalVelocity) * 0.5f * deltaTime;
            Vector3 startPosition = transform.position;
            CollisionFlags collisions = controller.Move(planarVelocity * deltaTime + Vector3.up * verticalDelta);
            bool isGrounded = (collisions & CollisionFlags.Below) != 0;
            if (isGrounded)
                verticalVelocity = GroundingSpeed;
            else if ((collisions & CollisionFlags.Above) != 0 && nextVerticalVelocity > 0f)
                verticalVelocity = 0f;
            else
                verticalVelocity = nextVerticalVelocity;

            Vector3 displacement = transform.position - startPosition;
            float distance = Vector3.ProjectOnPlane(displacement, Vector3.up).magnitude;
            if (isGrounded)
            {
                distanceSinceFootstep += distance;
                if (distanceSinceFootstep >= FootstepSpacing)
                {
                    distanceSinceFootstep %= FootstepSpacing;
                    CombatNoise.Emit(transform.position, sprinting ? 7f : 2.5f);
                }
            }
            else
                distanceSinceFootstep = 0f;

            animator.SetFloat(Speed, distance / deltaTime, 0.09f, deltaTime);
            animator.SetBool(Grounded, isGrounded);
            animator.SetFloat(VerticalSpeed, verticalVelocity);
        }
    }
}
