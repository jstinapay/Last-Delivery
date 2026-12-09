using System.Collections;
using LastDelivery.Missions;
using LastDelivery.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDelivery.UI
{
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed class MissionMenus : MonoBehaviour
    {
        private enum Screen
        {
            Playing,
            Paused,
            Dying,
            Failed,
            Complete,
            Ending
        }

        [SerializeField] private PlayerHealth player;
        [SerializeField] private MissionManager mission;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject failedPanel;
        [SerializeField] private GameObject completePanel;
        [SerializeField] private CanvasGroup endingPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseMainMenuButton;
        [SerializeField] private Button failedRestartButton;
        [SerializeField] private Button failedMainMenuButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button completeMainMenuButton;
        [SerializeField] private Camera missionCamera;
        [SerializeField] private Camera endingCamera;
        [SerializeField] private Transform endingCameraEnd;
        [SerializeField] private TMP_Text endingCaption;
        [SerializeField] private CanvasGroup creditsPanel;
        [SerializeField] private Transform campReceiver;
        [SerializeField] private Transform receiverMark;
        [SerializeField] private Animator receiverAnimator;
        [SerializeField] private AudioSource endingMusic;
        [SerializeField] private AudioSource menuAudio;
        [SerializeField] private AudioClip confirmSound;

        private const float DeathAnimationTime = 0.86f;
        private const float ResultHold = 2.8f;
        private const float HandoffShotDuration = 5.5f;
        private const float CreditsFadeDuration = 1.4f;
        private const float CreditsHold = 6f;
        private const float ReceiverWalkDuration = 1.4f;

        private PlayerInput input;
        private ThirdPersonCameraOrbit orbit;
        private PlayerHealthHud hud;
        private Screen screen;
        private bool ownsPause;
        private bool inputWasActive;
        private bool leaving;
        private float previousTimeScale;
        private bool previousAudioPause;

        private void Awake()
        {
            input = player.GetComponent<PlayerInput>();
            orbit = player.GetComponent<ThirdPersonCameraOrbit>();
            hud = player.GetComponent<PlayerHealthHud>();
            resumeButton.onClick.AddListener(Resume);
            pauseRestartButton.onClick.AddListener(Restart);
            pauseMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            failedRestartButton.onClick.AddListener(Restart);
            failedMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            continueButton.onClick.AddListener(ContinueToEnding);
            completeMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            menuAudio.ignoreListenerPause = true;
            endingMusic.ignoreListenerPause = true;
        }

        private void Update()
        {
            if (leaving)
                return;

            if (screen == Screen.Playing)
            {
                if (!player.IsAlive)
                {
                    screen = Screen.Dying;
                    hud.SetVisible(false);
                    StartCoroutine(ShowFailureAfterFall());
                }
                else if (mission.State == MissionState.Complete)
                {
                    OpenMenu(Screen.Complete, completePanel, continueButton);
                    StartCoroutine(BeginEndingAfterResult());
                }
                else if (PausePressed())
                    OpenMenu(Screen.Paused, pausePanel, resumeButton);
            }
            else if (screen == Screen.Paused)
            {
                if (!player.IsAlive)
                {
                    pausePanel.SetActive(false);
                    OpenMenu(Screen.Failed, failedPanel, failedRestartButton);
                }
                else if (PausePressed())
                    Resume();
            }
        }

        private static bool PausePressed() => Keyboard.current?.escapeKey.wasPressedThisFrame == true
            || Gamepad.current?.startButton.wasPressedThisFrame == true;

        private IEnumerator ShowFailureAfterFall()
        {
            yield return new WaitForSecondsRealtime(DeathAnimationTime);
            OpenMenu(Screen.Failed, failedPanel, failedRestartButton);
        }

        private void OpenMenu(Screen next, GameObject panel, Button focus)
        {
            screen = next;
            if (!ownsPause)
            {
                previousTimeScale = Time.timeScale;
                previousAudioPause = AudioListener.pause;
                inputWasActive = input.inputIsActive;
                ownsPause = true;
            }

            Time.timeScale = 0f;
            AudioListener.pause = true;
            input.DeactivateInput();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            hud.SetVisible(false);
            panel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        private void Resume()
        {
            if (screen != Screen.Paused || leaving)
                return;

            PlayConfirmation();
            screen = Screen.Playing;
            pausePanel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
            hud.SetVisible(true);
            RestoreSimulation();
            StartCoroutine(RestoreInputNextFrame());
        }

        private IEnumerator RestoreInputNextFrame()
        {
            // Keep the click or key that closed the menu from firing the pistol.
            yield return null;
            if (screen != Screen.Playing || leaving || !player.IsAlive)
                yield break;

            if (inputWasActive && mission.State == MissionState.Active)
            {
                input.ActivateInput();
                if (orbit.isActiveAndEnabled)
                    orbit.RefreshCursor();
            }
        }

        private IEnumerator BeginEndingAfterResult()
        {
            yield return new WaitForSecondsRealtime(ResultHold);
            BeginEnding();
        }

        private void ContinueToEnding()
        {
            if (screen != Screen.Complete || leaving)
                return;

            PlayConfirmation();
            BeginEnding();
        }

        private void BeginEnding()
        {
            if (screen != Screen.Complete || leaving)
                return;

            screen = Screen.Ending;
            completePanel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
            endingPanel.alpha = 0f;
            endingPanel.gameObject.SetActive(true);
            missionCamera.enabled = false;
            endingCamera.enabled = true;
            StartCoroutine(PlayEnding());
        }

        private IEnumerator PlayEnding()
        {
            Transform shot = endingCamera.transform;
            Vector3 startPosition = shot.position;
            Quaternion startRotation = shot.rotation;
            Vector3 receiverStart = campReceiver.position;
            endingCaption.SetText("Thank you. This will keep the camp going another night.");
            endingMusic.Play();
            receiverAnimator.Play("Walk", 0, 0f);
            bool receiving = false;

            for (float elapsed = 0f; elapsed < HandoffShotDuration; elapsed += Time.unscaledDeltaTime)
            {
                float cameraProgress = Mathf.SmoothStep(0f, 1f, elapsed / HandoffShotDuration);
                shot.SetPositionAndRotation(Vector3.Lerp(startPosition, endingCameraEnd.position, cameraProgress),
                    Quaternion.Slerp(startRotation, endingCameraEnd.rotation, cameraProgress));

                float receiverProgress = Mathf.Clamp01(elapsed / ReceiverWalkDuration);
                campReceiver.position = Vector3.Lerp(receiverStart, receiverMark.position, receiverProgress);
                if (receiverProgress >= 1f && !receiving)
                {
                    receiverAnimator.Play("Receive", 0, 0f);
                    receiving = true;
                }
                endingPanel.alpha = Mathf.Clamp01((elapsed - ReceiverWalkDuration) * 2f);
                yield return null;
            }

            creditsPanel.alpha = 0f;
            creditsPanel.gameObject.SetActive(true);
            for (float elapsed = 0f; elapsed < CreditsFadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                creditsPanel.alpha = Mathf.SmoothStep(0f, 1f, elapsed / CreditsFadeDuration);
                yield return null;
            }
            creditsPanel.alpha = 1f;
            endingPanel.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(CreditsHold - 1f);

            float musicLevel = endingMusic.volume;
            for (float elapsed = 0f; elapsed < 1f; elapsed += Time.unscaledDeltaTime)
            {
                endingMusic.volume = Mathf.Lerp(musicLevel, 0f, elapsed);
                yield return null;
            }

            Load(MainMenu.SceneName, playSound: false);
        }

        private void PlayConfirmation()
        {
            if (confirmSound != null)
                menuAudio.PlayOneShot(confirmSound);
        }

        private void Restart() => Load(MainMenu.MissionScene);

        private void ReturnToMainMenu() => Load(MainMenu.SceneName);

        private void Load(string scene, bool playSound = true)
        {
            if (leaving)
                return;

            leaving = true;
            if (playSound)
                PlayConfirmation();
            StartCoroutine(ChangeScene(scene, playSound));
        }

        private IEnumerator ChangeScene(string scene, bool playSound)
        {
            if (playSound)
                yield return new WaitForSecondsRealtime(0.13f);

            RestoreSimulation();
            SceneManager.LoadScene(scene);
        }

        private void OnDestroy() => RestoreSimulation();

        private void RestoreSimulation()
        {
            if (!ownsPause)
                return;

            Time.timeScale = previousTimeScale;
            AudioListener.pause = previousAudioPause;
            ownsPause = false;
        }
    }
}
