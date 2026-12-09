using LastDelivery.Combat;
using LastDelivery.Player;
using LastDelivery.Vehicles;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Missions
{
    [DefaultExecutionOrder(-8)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MissionManager))]
    public sealed class MissionCutscenes : MonoBehaviour
    {
        private enum Beat { None, Briefing, Escort, Handoff, Encounter }

        [SerializeField] private PlayerHealth player;
        [SerializeField] private CinemachineCamera shotCamera;
        [SerializeField] private CinemachineBrain cameraBrain;
        [SerializeField] private Transform safehouseShot, cargoShot, garageControlsShot, garageRevealShot;
        [SerializeField] private Transform campReceiverShot, campReceiverEndShot, receiverMark;
        [SerializeField] private Transform campApproachShot;
        [SerializeField] private BoxCollider campApproachReveal;
        [SerializeField] private Animator receiver;
        [SerializeField] private CanvasGroup subtitles;
        [SerializeField] private GameObject captionPanel;
        [SerializeField] private TMP_Text caption, skipHint;
        [SerializeField] private AudioSource radio, endingMusic;
        [SerializeField] private AudioClip radioClick, unloadSound;

        private const float BriefingDuration = 7f;
        private const float BriefingCut = 2.8f;
        private const float EscortCut = 2.2f;
        private const float EscortDuration = 8f;
        private const float UnloadStart = 0.35f;
        private const float UnloadDuration = 1.05f;
        private const float HandoffCut = 2.1f;
        private const float ReceiverWalkDuration = 1.4f;
        private const float HandoffDuration = 7f;
        private const float EncounterDuration = 1.15f;
        private const float EncounterZoomDuration = .75f;
        private const float EncounterWideFov = 44f;
        private const float EncounterTightFov = 33f;

        private MissionManager mission;
        private PlayerInput input;
        private PlayerHealthHud hud;
        private PlayerMotorcycleRider rider;
        private ThirdPersonPlayerController movement;
        private ThirdPersonCameraOrbit orbit;
        private PlayerPistolCombat combat;

        private Beat beat;
        private float elapsed;
        private bool secondShot, holdingResultShot, inputWasActive, movementWasEnabled, combatWasEnabled, riderWasEnabled;
        private PrioritySettings previousCameraPriority;
        private MotorcycleMount mountedBike;
        private MilitaryEscort escort;
        private bool campApproachRevealed, previousBrainIgnoreTimeScale, previousAudioPause;
        private float previousTimeScale;
        private LensSettings previousLens;
        private int encounterCameraOverride;

        private Transform cargo, dropOff;
        private Vector3 handoffCameraPosition;
        private Pose loadedPose, receiverStart;
        private bool unloadCuePlayed, receiverAtMark;
        private float radioCueUntil;

        internal bool IsPlaying => beat != Beat.None;
        internal bool IsRadioCueActive => IsPlaying && Time.time < radioCueUntil;

        private void Awake()
        {
            mission = GetComponent<MissionManager>();
            input = player.GetComponent<PlayerInput>();
            hud = player.GetComponent<PlayerHealthHud>();
            rider = player.GetComponent<PlayerMotorcycleRider>();
            movement = player.GetComponent<ThirdPersonPlayerController>();
            orbit = player.GetComponent<ThirdPersonCameraOrbit>();
            combat = player.GetComponent<PlayerPistolCombat>();
            handoffCameraPosition = shotCamera.transform.position;
        }

        private void OnEnable() => player.Damaged += InterruptOnDamage;

        private void Start()
        {
            Begin(Beat.Briefing, safehouseShot);
            RadioLine("Camp radio", "We’re down to our last magazines.");
        }

        internal void BeginEscort(MilitaryEscort deployment, bool postManned)
        {
            // The editor checkpoint shortcut can jump directly out of the briefing.
            if (beat is Beat.Briefing or Beat.Encounter)
                End(restoreGameplay: true);

            escort = deployment;
            Begin(Beat.Escort, garageControlsShot);
            if (postManned)
                RadioLine("Checkpoint radio", "You cleared the road. We’ll ride with you.");
            else
                RadioLine("Reserve crew", "Reserve crew here. We’ll ride with you.");
        }

        internal void EndEscort(MilitaryEscort deployment)
        {
            if (beat == Beat.Escort && escort == deployment)
                End(restoreGameplay: true);
        }

        internal void BeginHandoff(Transform loadedCargo, Transform deliveryMark)
        {
            cargo = loadedCargo;
            dropOff = deliveryMark;
            loadedPose = new Pose(cargo.localPosition, cargo.localRotation);
            receiverStart = new Pose(receiver.transform.position, receiver.transform.rotation);
            unloadCuePlayed = false;
            receiverAtMark = false;

            Begin(Beat.Handoff, campReceiverShot);
            // The arrival zone allows several parking positions. Reframe around the actual transfer.
            Vector3 center = (cargo.position + dropOff.position) * 0.5f;
            Vector3 offset = handoffCameraPosition - dropOff.position;
            float spread = Vector3.Distance(cargo.position, dropOff.position);
            Vector3 position = center + offset * Mathf.Max(1f, spread / 5f);
            shotCamera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(center - position));
        }

        internal bool TryBeginEncounter(Transform shot)
        {
            if (!isActiveAndEnabled || IsPlaying || shot == null || cameraBrain == null || !player.IsAlive
                || mission.State != MissionState.Active || Time.timeScale <= 0f || combat.IsPickingUpShotgun)
                return false;

            Begin(Beat.Encounter, shot);
            previousLens = shotCamera.Lens;
            shotCamera.Lens.FieldOfView = EncounterWideFov;
            previousBrainIgnoreTimeScale = cameraBrain.IgnoreTimeScale;
            cameraBrain.IgnoreTimeScale = true;
            // Override the output without changing the underlying walking or riding camera priority.
            encounterCameraOverride = cameraBrain.SetCameraOverride(-1, 100, null, shotCamera, 1f, -1f);
            previousTimeScale = Time.timeScale;
            previousAudioPause = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            return true;
        }

        internal void EndEncounter()
        {
            if (beat == Beat.Encounter)
                End(restoreGameplay: true);
        }

        private void Begin(Beat next, Transform firstShot)
        {
            beat = next;
            elapsed = 0f;
            secondShot = false;
            caption.text = string.Empty;
            captionPanel.SetActive(false);
            skipHint.text = Gamepad.current != null ? "Tab / View   Skip" : "Tab   Skip";
            subtitles.alpha = 1f;
            subtitles.gameObject.SetActive(true);

            inputWasActive = input.inputIsActive;
            movementWasEnabled = movement.enabled;
            combatWasEnabled = combat.enabled;
            riderWasEnabled = rider.enabled;
            mountedBike = rider.MountedMotorcycle;
            if (mountedBike != null)
                mountedBike.SetControlsSuspended(true);
            if (movementWasEnabled && next != Beat.Encounter)
                movement.StopMoving();
            movement.enabled = false;
            combat.enabled = false;
            rider.enabled = false;
            input.DeactivateInput();
            orbit.RefreshCursor();
            hud.SetVisible(false);

            SetShot(firstShot);
            previousCameraPriority = shotCamera.Priority;
            if (next != Beat.Encounter)
                shotCamera.Priority = 100;
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                if (!campApproachRevealed && campApproachReveal != null
                    && campApproachReveal.bounds.Contains(player.transform.position))
                    campApproachRevealed = TryBeginEncounter(campApproachShot);
                return;
            }
            if (!player.IsAlive)
            {
                if (beat == Beat.Handoff)
                    CancelHandoff();
                End(restoreGameplay: false);
                return;
            }

            if (beat == Beat.Encounter)
            {
                UpdateEncounter();
                return;
            }

            bool paused = Time.timeScale == 0f;
            subtitles.alpha = paused ? 0f : 1f;
            if (paused)
                return;

            if (SkipPressed())
            {
                FinishBeat();
                return;
            }

            elapsed += Time.deltaTime;
            switch (beat)
            {
                case Beat.Briefing:
                    if (elapsed >= BriefingDuration)
                        FinishBeat();
                    else if (!secondShot && elapsed >= BriefingCut)
                    {
                        secondShot = true;
                        SetShot(cargoShot);
                        RadioLine("Camp radio", "Bring the crate to camp. The checkpoint is our only way through.");
                    }
                    break;
                case Beat.Escort:
                    if (elapsed >= EscortDuration)
                        FinishBeat();
                    else if (!secondShot && elapsed >= EscortCut)
                    {
                        secondShot = true;
                        SetShot(garageRevealShot);
                    }
                    break;
                case Beat.Handoff:
                    UpdateHandoff();
                    break;
            }
        }

        private static bool SkipPressed() => Keyboard.current?.tabKey.wasPressedThisFrame == true
            || Gamepad.current?.selectButton.wasPressedThisFrame == true;

        private void UpdateEncounter()
        {
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= EncounterDuration || SkipPressed())
            {
                EndEncounter();
                return;
            }

            float zoom = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / EncounterZoomDuration));
            shotCamera.Lens.FieldOfView = Mathf.Lerp(EncounterWideFov, EncounterTightFov, zoom);
        }

        private void UpdateHandoff()
        {
            if (elapsed >= HandoffDuration)
            {
                FinishHandoff();
                return;
            }

            if (elapsed < HandoffCut)
            {
                float progress = Mathf.Clamp01((elapsed - UnloadStart) / UnloadDuration);
                // Keep the original parent until the entire delivery commits.
                Vector3 start = cargo.parent.TransformPoint(loadedPose.position);
                Quaternion rotation = cargo.parent.rotation * loadedPose.rotation;
                Vector3 lift = Vector3.up * (Mathf.Sin(Mathf.PI * progress) * 0.8f);
                float blend = Mathf.SmoothStep(0f, 1f, progress);
                cargo.SetPositionAndRotation(Vector3.Lerp(start, dropOff.position, blend) + lift,
                    Quaternion.Slerp(rotation, dropOff.rotation, blend));
                if (progress >= 1f)
                    PlayUnloadCue();
                return;
            }

            if (!secondShot)
            {
                secondShot = true;
                cargo.SetPositionAndRotation(dropOff.position, dropOff.rotation);
                PlayUnloadCue();
                endingMusic.Play();
                receiver.Play("Walk", 0, 0f);
            }

            float timeInShot = elapsed - HandoffCut;
            float dolly = Mathf.SmoothStep(0f, 1f, timeInShot / (HandoffDuration - HandoffCut));
            shotCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(campReceiverShot.position, campReceiverEndShot.position, dolly),
                Quaternion.Slerp(campReceiverShot.rotation, campReceiverEndShot.rotation, dolly));

            if (!receiverAtMark)
            {
                float walk = Mathf.Clamp01(timeInShot / ReceiverWalkDuration);
                Vector3 path = receiverMark.position - receiverStart.position;
                receiver.transform.SetPositionAndRotation(Vector3.Lerp(receiverStart.position, receiverMark.position, walk),
                    Quaternion.LookRotation(path));
                if (walk >= 1f)
                {
                    ReceiveCargo();
                    ShowLine("Camp receiver", "You made it. This will keep us going another night.");
                }
            }
        }

        private void FinishBeat()
        {
            switch (beat)
            {
                case Beat.Briefing:
                    End(restoreGameplay: true);
                    break;
                case Beat.Escort:
                    escort.FinishDeployment();
                    break;
                case Beat.Handoff:
                    FinishHandoff();
                    break;
            }
        }

        private void FinishHandoff()
        {
            PlayUnloadCue();
            if (!receiverAtMark)
                ReceiveCargo();
            mission.FinishDelivery();
            endingMusic.ignoreListenerPause = true;
            if (!endingMusic.isPlaying)
                endingMusic.Play();

            if (mountedBike != null)
                mountedBike.StopDriving(rider);
            SetShot(campReceiverEndShot);
            holdingResultShot = true;
            End(restoreGameplay: false);
        }

        private void CancelHandoff()
        {
            if (cargo != null)
                cargo.SetLocalPositionAndRotation(loadedPose.position, loadedPose.rotation);
            if (receiver != null)
            {
                receiver.transform.SetPositionAndRotation(receiverStart.position, receiverStart.rotation);
                receiver.Play("Idle", 0, 0f);
            }
            if (endingMusic != null)
                endingMusic.Stop();
            mission.CancelDelivery();
        }

        private void ReceiveCargo()
        {
            receiverAtMark = true;
            Vector3 towardCrate = Vector3.ProjectOnPlane(dropOff.position - receiverMark.position, Vector3.up);
            receiver.transform.SetPositionAndRotation(receiverMark.position, Quaternion.LookRotation(towardCrate));
            receiver.Play("Receive", 0, 0f);
        }

        private void PlayUnloadCue()
        {
            if (unloadCuePlayed)
                return;
            unloadCuePlayed = true;
            if (unloadSound != null)
                AudioSource.PlayClipAtPoint(unloadSound, dropOff.position, 0.8f);
        }

        private void InterruptOnDamage()
        {
            if (beat == Beat.Escort)
                escort.FinishDeployment();
            else if (beat == Beat.Encounter)
                EndEncounter();
        }

        private void SetShot(Transform shot) => shotCamera.transform.SetPositionAndRotation(shot.position, shot.rotation);

        private void RadioLine(string speaker, string line)
        {
            ShowLine(speaker, line);
            radioCueUntil = Time.time + 1.8f;
            if (radioClick != null)
                radio.PlayOneShot(radioClick);
        }

        private void ShowLine(string speaker, string line)
        {
            caption.text = $"<color=#CDD292>{speaker}</color>  •  {line}";
            captionPanel.SetActive(true);
        }

        private void End(bool restoreGameplay)
        {
            if (beat == Beat.Encounter)
            {
                if (cameraBrain != null)
                {
                    cameraBrain.ReleaseCameraOverride(encounterCameraOverride);
                    cameraBrain.IgnoreTimeScale = previousBrainIgnoreTimeScale;
                }
                if (shotCamera != null)
                    shotCamera.Lens = previousLens;
                Time.timeScale = previousTimeScale;
                AudioListener.pause = previousAudioPause;
            }

            beat = Beat.None;
            escort = null;
            if (subtitles != null)
                subtitles.gameObject.SetActive(false);
            if (!holdingResultShot && shotCamera != null)
                shotCamera.Priority = previousCameraPriority;
            if (mountedBike != null)
                mountedBike.SetControlsSuspended(false);
            mountedBike = null;

            if (!restoreGameplay || player == null || !player.isActiveAndEnabled || !player.IsAlive)
                return;

            movement.enabled = movementWasEnabled;
            combat.enabled = combatWasEnabled;
            rider.enabled = riderWasEnabled;
            if (inputWasActive && Time.timeScale > 0f)
                input.ActivateInput();
            orbit.RefreshCursor();
            hud.SetVisible(Time.timeScale > 0f);
        }

        private void OnDisable()
        {
            if (player != null)
                player.Damaged -= InterruptOnDamage;
            if (beat == Beat.Handoff)
                CancelHandoff();
            if (IsPlaying)
                End(restoreGameplay: gameObject.activeInHierarchy);
            if (holdingResultShot && shotCamera != null)
            {
                shotCamera.Priority = previousCameraPriority;
            }
            holdingResultShot = false;
        }
    }
}
