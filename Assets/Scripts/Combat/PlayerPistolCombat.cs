using LastDelivery.Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Combat
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(PlayerInput), typeof(PlayerMotorcycleRider))]
    public sealed class PlayerPistolCombat : MonoBehaviour
    {
        [SerializeField] private PistolWeapon pistol;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform shootingArm;
        [SerializeField, Min(0f)] private float aimZoom = 13f;

        private static readonly int AimState = Animator.StringToHash("Pistol.Aim");
        private static readonly int FireState = Animator.StringToHash("Pistol.Fire");
        private static readonly int ReloadState = Animator.StringToHash("Pistol.Reload");
        private const float FirePoseTime = 0.26f;

        private ThirdPersonPlayerController walking;
        private PlayerMotorcycleRider rider;
        private Camera view;
        private CinemachineBrain brain;
        private CinemachineCamera zoomedCamera;
        private CinemachineThirdPersonFollow aimingFollow;
        private Vector3 defaultShoulder;
        private float defaultFov;
        private InputAction attack;
        private InputAction aim;
        private InputAction reload;
        private InputAction look;
        private Transform ridingAimTarget;
        private Quaternion originalChaseRotation;
        private Vector2 ridingLook;
        private bool capturedRidingCursor;
        private int pistolLayer;
        private float firePoseEndsAt;
        private bool playingAction;
        private bool fireRequested;

        public bool IsAiming { get; private set; }
        public float SpreadDegrees => rider.IsMounted
            ? (IsAiming ? 3.2f : 5.5f)
            : (IsAiming ? 0.35f : 2.2f);

        private void Awake()
        {
            walking = GetComponent<ThirdPersonPlayerController>();
            rider = GetComponent<PlayerMotorcycleRider>();
        }

        private void Start()
        {
            var actions = GetComponent<PlayerInput>().actions;
            attack = actions.FindAction("Player/Attack", throwIfNotFound: true);
            aim = actions.FindAction("Player/Aim", throwIfNotFound: true);
            reload = actions.FindAction("Player/Reload", throwIfNotFound: true);
            look = actions.FindAction("Player/Look", throwIfNotFound: true);
            view = Camera.main;
            brain = view != null ? view.GetComponent<CinemachineBrain>() : null;
            pistolLayer = animator.GetLayerIndex("Pistol");
        }

        private void Update()
        {
            IsAiming = aim.IsPressed();
            fireRequested = attack.WasPressedThisFrame();
            walking.FaceCamera = IsAiming || Time.time < firePoseEndsAt;
            UpdateRidingLook();
            UpdateZoom();

            if (reload.WasPressedThisFrame() && pistol.TryReload())
                PlayAction(ReloadState);

            bool firingPose = Time.time < firePoseEndsAt;
            if (playingAction && !pistol.IsReloading && !firingPose)
            {
                animator.CrossFadeInFixedTime(AimState, 0.09f, pistolLayer);
                playingAction = false;
            }

            float targetWeight = IsAiming || fireRequested || pistol.IsReloading || firingPose ? 1f : 0f;
            float weight = Mathf.MoveTowards(animator.GetLayerWeight(pistolLayer), targetWeight, Time.deltaTime * 12f);
            animator.SetLayerWeight(pistolLayer, weight);
        }

        private void LateUpdate()
        {
            if (view == null || pistol.IsReloading || (!IsAiming && !fireRequested && Time.time >= firePoseEndsAt))
                return;

            Ray sightLine = view.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            var chassis = rider.IsMounted ? GetComponentInParent<Rigidbody>() : null;
            Transform motorcycle = chassis != null ? chassis.transform : null;
            Vector3 point = pistol.AimPoint(sightLine, transform, motorcycle);
            Vector3 towardPoint = point - pistol.Muzzle.position;
            if (Vector3.Dot(towardPoint, sightLine.direction) <= 0f)
                towardPoint = sightLine.direction;

            // The baked arm motion provides recoil and reload. Limit aim correction during recoil.
            Quaternion correction = Quaternion.FromToRotation(pistol.Muzzle.forward, towardPoint);
            float weight = Time.time < firePoseEndsAt ? 0.65f : animator.GetLayerWeight(pistolLayer);
            shootingArm.rotation = Quaternion.Slerp(Quaternion.identity, correction, weight) * shootingArm.rotation;

            if (!fireRequested || !pistol.TryFire(point, sightLine.direction, SpreadDegrees, transform, motorcycle))
                return;

            firePoseEndsAt = Time.time + FirePoseTime;
            PlayAction(FireState);
        }

        private void PlayAction(int state)
        {
            animator.SetLayerWeight(pistolLayer, 1f);
            animator.CrossFadeInFixedTime(state, 0.04f, pistolLayer, 0f);
            playingAction = true;
        }

        private void UpdateZoom()
        {
            var active = brain != null ? brain.ActiveVirtualCamera as CinemachineCamera : null;
            if (zoomedCamera != active)
            {
                RestoreAimCamera();
                zoomedCamera = active;
                if (active != null)
                {
                    defaultFov = active.Lens.FieldOfView;
                    aimingFollow = active.GetComponent<CinemachineThirdPersonFollow>();
                    if (aimingFollow != null)
                        defaultShoulder = aimingFollow.ShoulderOffset;
                }
            }

            float blend = 1f - Mathf.Exp(-13f * Time.deltaTime);
            if (zoomedCamera != null)
            {
                float target = IsAiming ? defaultFov - aimZoom : defaultFov;
                zoomedCamera.Lens.FieldOfView = Mathf.Lerp(zoomedCamera.Lens.FieldOfView, target, blend);
            }

            if (aimingFollow != null)
            {
                Vector3 shoulder = IsAiming ? defaultShoulder + Vector3.left * 0.66f : defaultShoulder;
                aimingFollow.ShoulderOffset = Vector3.Lerp(aimingFollow.ShoulderOffset, shoulder, blend);
            }
        }

        private void RestoreAimCamera()
        {
            if (zoomedCamera != null)
                zoomedCamera.Lens.FieldOfView = defaultFov;
            if (aimingFollow != null)
                aimingFollow.ShoulderOffset = defaultShoulder;
            zoomedCamera = null;
            aimingFollow = null;
        }

        private void UpdateRidingLook()
        {
            var ridingCamera = rider.RidingCamera;
            var target = ridingCamera != null ? ridingCamera.Follow : null;
            if (target != ridingAimTarget)
            {
                RestoreChaseCamera();
                ridingAimTarget = target;
                if (target != null)
                    originalChaseRotation = target.localRotation;
            }

            if (target == null)
                return;

            bool capture = IsAiming && Application.isFocused && Keyboard.current?.escapeKey.isPressed != true;
            if (capture != capturedRidingCursor)
            {
                Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !capture;
                capturedRidingCursor = capture;
            }

            if (capture)
            {
                Vector2 delta = look.ReadValue<Vector2>() * 0.16f;
                ridingLook.x = Mathf.Clamp(ridingLook.x + delta.x, -65f, 65f);
                ridingLook.y = Mathf.Clamp(ridingLook.y - delta.y, -45f, 42f);
            }
            else
                ridingLook = Vector2.zero;

            Quaternion desired = Quaternion.Euler(0f, ridingLook.x, 0f)
                * originalChaseRotation * Quaternion.Euler(ridingLook.y, 0f, 0f);
            target.localRotation = Quaternion.Slerp(target.localRotation, desired,
                1f - Mathf.Exp(-21f * Time.deltaTime));
        }

        private void RestoreChaseCamera()
        {
            if (ridingAimTarget != null)
                ridingAimTarget.localRotation = originalChaseRotation;
            if (capturedRidingCursor && rider != null && rider.IsMounted)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            capturedRidingCursor = false;
            ridingLook = Vector2.zero;
            ridingAimTarget = null;
        }

        private void OnDisable()
        {
            RestoreChaseCamera();
            if (walking != null)
                walking.FaceCamera = false;
            RestoreAimCamera();
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !Application.isPlaying)
                return;

            if (IsAiming)
            {
                Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;
                float gap = rider.IsMounted ? 7f : 4f;
                GUI.DrawTexture(new Rect(center.x - gap - 6f, center.y, 6f, 1f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(center.x + gap, center.y, 6f, 1f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(center.x, center.y - gap - 6f, 1f, 6f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(center.x, center.y + gap, 1f, 6f), Texture2D.whiteTexture);
            }

            GUI.Label(new Rect(Screen.width - 132f, Screen.height - 41f, 120f, 25f),
                pistol.IsReloading ? "Reloading…" : $"{pistol.RoundsInMagazine} / {pistol.ReserveRounds}");
        }
    }
}
