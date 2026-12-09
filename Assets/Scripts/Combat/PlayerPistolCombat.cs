using System;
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
        [SerializeField] private PistolWeapon shotgun;
        [SerializeField] private GameObject pistolModel;
        [SerializeField] private Transform shotgunModel;
        [SerializeField] private Transform shotgunSupportGrip;
        [SerializeField] private Transform supportUpperArm;
        [SerializeField] private Transform supportLowerArm;
        [SerializeField] private Transform supportHand;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform shootingArm;
        [SerializeField, Min(0f)] private float aimZoom = 13f;

        private static readonly int AimState = Animator.StringToHash("Pistol.Aim");
        private static readonly int FireState = Animator.StringToHash("Pistol.Fire");
        private static readonly int ReloadState = Animator.StringToHash("Pistol.Reload");
        private static readonly int PickupState = Animator.StringToHash("Base Layer.Shotgun Pickup");
        private static readonly int LocomotionState = Animator.StringToHash("Base Layer.Locomotion");
        private const float FirePoseTime = 0.26f;
        private const float PickupContact = 0.31f;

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
        private InputAction swapWeapon;
        private InputAction look;
        private Transform ridingAimTarget;
        private Quaternion originalChaseRotation;
        private Vector2 ridingLook;
        private bool capturedRidingCursor;
        private int pistolLayer;
        private float firePoseEndsAt;
        private bool playingAction;
        private bool fireRequested;
        private PlayerHealth health;
        private Action collectShotgun;
        private float pickupStartedAt;
        private Transform pickupProp;
        private Transform pickupPropParent;
        private Pose pickupPropPose;
        private Vector3 pickupPropScale;
        private Quaternion pickupCarryRotation;
        private bool liftedPickupProp;

        private bool shotgunSelected;
        public bool HasShotgun { get; private set; }
        public PistolWeapon EquippedWeapon => shotgunSelected && !rider.IsMounted ? shotgun : pistol;
        public bool ShotgunEquipped => EquippedWeapon != pistol;
        internal string SwapBinding => swapWeapon?.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions) ?? "Q";
        public bool IsAiming { get; private set; }
        internal bool IsPickingUpShotgun => walking.IsPickingUp;

        internal void UnlockShotgun()
        {
            HasShotgun = true;
            EquipShotgun(true);
        }

        internal bool TryStartShotgunPickup(Transform prop, Action collect)
        {
            if (!isActiveAndEnabled || rider.IsMounted || !animator.HasState(0, PickupState)
                || !walking.BeginPickup(prop.position))
                return false;

            collectShotgun = collect;
            pickupStartedAt = Time.time;
            pickupProp = prop;
            pickupPropParent = prop.parent;
            pickupPropPose = new Pose(prop.localPosition, prop.localRotation);
            pickupPropScale = prop.localScale;
            liftedPickupProp = false;
            Vector3 pickupForward = Vector3.ProjectOnPlane(prop.position - transform.position, Vector3.up);
            pickupCarryRotation = pickupForward.sqrMagnitude > .01f && shotgunModel != null
                ? Quaternion.LookRotation(pickupForward.normalized + Vector3.down * .15f) * shotgunModel.localRotation
                : prop.rotation;
            EquippedWeapon.CancelReload();
            IsAiming = false;
            fireRequested = false;
            firePoseEndsAt = 0f;
            playingAction = false;
            RestoreAimCamera();
            animator.SetLayerWeight(pistolLayer, 0f);
            pistolModel.SetActive(false);
            animator.CrossFadeInFixedTime(PickupState, .09f, 0, 0f);
            return true;
        }

        private void UpdateShotgunPickup()
        {
            var state = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash != PickupState)
            {
                if (Time.time > pickupStartedAt + .25f)
                    EndShotgunPickup();
                return;
            }

            if (state.normalizedTime >= PickupContact && !liftedPickupProp)
            {
                liftedPickupProp = true;
                pickupProp.SetParent(supportHand, true);
                pickupProp.SetPositionAndRotation(supportHand.position, pickupCarryRotation);
            }

            if (state.normalizedTime >= .96f)
            {
                var collect = collectShotgun;
                EndShotgunPickup();
                collect?.Invoke();
            }
        }

        private void EndShotgunPickup()
        {
            collectShotgun = null;
            walking.EndPickup();
            if (liftedPickupProp && pickupProp != null && pickupPropParent != null)
            {
                pickupProp.SetParent(pickupPropParent, false);
                pickupProp.SetLocalPositionAndRotation(pickupPropPose.position, pickupPropPose.rotation);
                pickupProp.localScale = pickupPropScale;
            }
            pickupProp = null;
            pickupPropParent = null;
            liftedPickupProp = false;
            if (health != null && health.IsAlive && pistolModel != null && animator != null)
            {
                pistolModel.SetActive(!shotgunSelected);
                animator.CrossFadeInFixedTime(LocomotionState, .12f, 0);
            }
        }

        private void EquipShotgun(bool selected)
        {
            if (shotgunSelected == selected)
                return;

            (shotgunSelected ? shotgun : pistol).CancelReload();
            shotgunSelected = selected;
            shotgun.gameObject.SetActive(selected);
            pistolModel.SetActive(!selected);
            firePoseEndsAt = 0f;
            playingAction = false;
            animator.CrossFadeInFixedTime(AimState, 0.09f, pistolLayer);
        }
        public float SpreadDegrees => rider.IsMounted
            ? (IsAiming ? 3.2f : 5.5f)
            : (IsAiming ? 0.35f : 2.2f);

        private void Awake()
        {
            walking = GetComponent<ThirdPersonPlayerController>();
            rider = GetComponent<PlayerMotorcycleRider>();
            health = GetComponent<PlayerHealth>();
        }

        private void Start()
        {
            var actions = GetComponent<PlayerInput>().actions;
            attack = actions.FindAction("Player/Attack", throwIfNotFound: true);
            aim = actions.FindAction("Player/Aim", throwIfNotFound: true);
            reload = actions.FindAction("Player/Reload", throwIfNotFound: true);
            look = actions.FindAction("Player/Look", throwIfNotFound: true);
            swapWeapon = actions.FindAction("Player/SwapWeapon");
            view = Camera.main;
            brain = view != null ? view.GetComponent<CinemachineBrain>() : null;
            pistolLayer = animator.GetLayerIndex("Pistol");
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            if (IsPickingUpShotgun)
            {
                UpdateShotgunPickup();
                return;
            }

            if (shotgunSelected && rider.IsMounted)
                EquipShotgun(false);
            else if (HasShotgun && !rider.IsMounted && swapWeapon?.WasPressedThisFrame() == true)
                EquipShotgun(!shotgunSelected);

            var weapon = EquippedWeapon;
            IsAiming = aim.IsPressed();
            fireRequested = attack.WasPressedThisFrame();
            walking.FaceCamera = IsAiming || Time.time < firePoseEndsAt;
            UpdateRidingLook();
            UpdateZoom();

            if (reload.WasPressedThisFrame() && weapon.TryReload())
                PlayAction(ReloadState);

            bool firingPose = Time.time < firePoseEndsAt;
            if (playingAction && !weapon.IsReloading && !firingPose)
            {
                animator.CrossFadeInFixedTime(AimState, 0.09f, pistolLayer);
                playingAction = false;
            }

            float targetWeight = IsAiming || fireRequested || weapon.IsReloading || firingPose ? 1f : 0f;
            float weight = Mathf.MoveTowards(animator.GetLayerWeight(pistolLayer), targetWeight, Time.deltaTime * 12f);
            animator.SetLayerWeight(pistolLayer, weight);
        }

        private void LateUpdate()
        {
            var weapon = EquippedWeapon;
            if (Time.timeScale == 0f || view == null || IsPickingUpShotgun)
                return;

            if (weapon.IsReloading)
            {
                if (ShotgunEquipped)
                {
                    // Release the foregrip during the middle of the baked reload, then restore support.
                    float gripWeight = Mathf.Clamp01((Mathf.Abs(weapon.ReloadProgress - 0.5f) - 0.30f) * 5f);
                    PlaceSupportHand(gripWeight);
                }
                return;
            }

            if (!IsAiming && !fireRequested && Time.time >= firePoseEndsAt)
                return;

            Ray sightLine = view.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            var chassis = rider.IsMounted ? GetComponentInParent<Rigidbody>() : null;
            Transform motorcycle = chassis != null ? chassis.transform : null;
            Vector3 point = weapon.AimPoint(sightLine, transform, motorcycle);
            Vector3 towardPoint = point - weapon.Muzzle.position;
            if (Vector3.Dot(towardPoint, sightLine.direction) <= 0f)
                towardPoint = sightLine.direction;

            // The baked arm motion provides recoil and reload. Limit aim correction during recoil.
            Quaternion correction = Quaternion.FromToRotation(weapon.Muzzle.forward, towardPoint);
            float weight = Time.time < firePoseEndsAt ? 0.65f : animator.GetLayerWeight(pistolLayer);
            shootingArm.rotation = Quaternion.Slerp(Quaternion.identity, correction, weight) * shootingArm.rotation;

            bool shotgunInHand = ShotgunEquipped;
            if (shotgunInHand)
                PlaceSupportHand(weight);

            float spread = shotgunInHand ? (IsAiming ? 5f : 8f) : SpreadDegrees;
            if (!fireRequested || !weapon.TryFire(point, sightLine.direction, spread, transform, motorcycle))
                return;

            firePoseEndsAt = Time.time + FirePoseTime;
            PlayAction(FireState);
        }

        private void PlaceSupportHand(float weight)
        {
            Vector3 shoulder = supportUpperArm.position;
            Vector3 offset = shotgunSupportGrip.position - shoulder;
            float upperLength = Vector3.Distance(shoulder, supportLowerArm.position);
            float lowerLength = Vector3.Distance(supportLowerArm.position, supportHand.position);
            if (offset.sqrMagnitude < 0.000001f || upperLength < 0.001f || lowerLength < 0.001f)
                return;

            Vector3 axis = offset.normalized;
            float reach = Mathf.Clamp(offset.magnitude, Mathf.Abs(upperLength - lowerLength) + 0.001f,
                upperLength + lowerLength - 0.001f);
            Vector3 bend = Vector3.ProjectOnPlane(-transform.up, axis).normalized;
            if (bend.sqrMagnitude < 0.001f)
                bend = Vector3.ProjectOnPlane(transform.right, axis).normalized;

            float along = (reach * reach + upperLength * upperLength - lowerLength * lowerLength) / (2f * reach);
            Vector3 elbow = shoulder + axis * along + bend * Mathf.Sqrt(Mathf.Max(0f, upperLength * upperLength - along * along));
            Quaternion upper = Quaternion.FromToRotation(supportLowerArm.position - shoulder, elbow - shoulder);
            supportUpperArm.rotation = Quaternion.Slerp(Quaternion.identity, upper, weight) * supportUpperArm.rotation;
            Quaternion lower = Quaternion.FromToRotation(supportHand.position - supportLowerArm.position,
                shoulder + axis * reach - supportLowerArm.position);
            supportLowerArm.rotation = Quaternion.Slerp(Quaternion.identity, lower, weight) * supportLowerArm.rotation;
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
            if (capture != capturedRidingCursor || (capture && Cursor.lockState != CursorLockMode.Locked))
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
            if (walking != null && IsPickingUpShotgun)
                EndShotgunPickup();
            RestoreChaseCamera();
            if (walking != null)
                walking.FaceCamera = false;
            RestoreAimCamera();
        }

    }
}
