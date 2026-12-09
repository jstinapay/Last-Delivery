using System.Collections;
using LastDelivery.Missions;
using LastDelivery.Player;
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
            Credits
        }

        [SerializeField] private PlayerHealth player;
        [SerializeField] private MissionManager mission;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject failedPanel;
        [SerializeField] private GameObject completePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseSettingsButton;
        [SerializeField] private Button pauseMainMenuButton;
        [SerializeField] private SettingsMenu settings;
        [SerializeField] private Button failedRestartButton;
        [SerializeField] private Button failedMainMenuButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button completeMainMenuButton;
        [SerializeField] private CanvasGroup creditsPanel;
        [SerializeField] private AudioSource endingMusic;
        [SerializeField] private AudioSource menuAudio;
        [SerializeField] private AudioClip confirmSound;

        private const float DeathAnimationTime = 0.86f;
        private const float ResultHold = 2.8f;
        private const float CreditsFadeDuration = 1.4f;
        private const float CreditsHold = 6f;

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
            pauseSettingsButton.onClick.AddListener(OpenSettings);
            settings.BackButton.onClick.AddListener(CloseSettings);
            pauseMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            failedRestartButton.onClick.AddListener(Restart);
            failedMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            continueButton.onClick.AddListener(ContinueToCredits);
            completeMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            menuAudio.ignoreListenerPause = true;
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
                    StartCoroutine(BeginCreditsAfterResult());
                }
                else if (PausePressed())
                {
                    mission.EndEncounter();
                    OpenMenu(Screen.Paused, pausePanel, resumeButton);
                }
            }
            else if (screen == Screen.Paused)
            {
                if (!player.IsAlive)
                {
                    if (settings.IsOpen)
                        settings.Hide();
                    pausePanel.SetActive(false);
                    OpenMenu(Screen.Failed, failedPanel, failedRestartButton);
                }
                else if (settings.IsOpen)
                {
                    if (PausePressed() || Gamepad.current?.buttonEast.wasPressedThisFrame == true)
                        CloseSettings();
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
            hud.SetVisible(!mission.CutscenePlaying);
            RestoreSimulation();
            StartCoroutine(RestoreInputNextFrame());
        }

        private void OpenSettings()
        {
            if (screen != Screen.Paused || leaving)
                return;

            pausePanel.SetActive(false);
            settings.Show();
        }

        private void CloseSettings()
        {
            settings.Hide();
            pausePanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(pauseSettingsButton.gameObject);
        }

        private IEnumerator RestoreInputNextFrame()
        {
            // Keep the click or key that closed the menu from firing the pistol.
            yield return null;
            if (screen != Screen.Playing || leaving || !player.IsAlive)
                yield break;

            if (inputWasActive && mission.State == MissionState.Active && !mission.CutscenePlaying)
            {
                input.ActivateInput();
                if (orbit.isActiveAndEnabled)
                    orbit.RefreshCursor();
            }
        }

        private IEnumerator BeginCreditsAfterResult()
        {
            yield return new WaitForSecondsRealtime(ResultHold);
            BeginCredits();
        }

        private void ContinueToCredits()
        {
            if (screen != Screen.Complete || leaving)
                return;

            PlayConfirmation();
            BeginCredits();
        }

        private void BeginCredits()
        {
            if (screen != Screen.Complete || leaving)
                return;

            screen = Screen.Credits;
            completePanel.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
            StartCoroutine(PlayCredits());
        }

        private IEnumerator PlayCredits()
        {
            endingMusic.ignoreListenerPause = true;
            if (!endingMusic.isPlaying)
                endingMusic.Play();

            creditsPanel.alpha = 0f;
            creditsPanel.gameObject.SetActive(true);
            for (float elapsed = 0f; elapsed < CreditsFadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                creditsPanel.alpha = Mathf.SmoothStep(0f, 1f, elapsed / CreditsFadeDuration);
                yield return null;
            }
            creditsPanel.alpha = 1f;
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
