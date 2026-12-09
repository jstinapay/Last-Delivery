using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDelivery.UI
{
    public sealed class MainMenu : MonoBehaviour
    {
        internal const string SceneName = "MainMenu";
        internal const string MissionScene = "FinalDelivery";

        [SerializeField] private Button startGame;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitGame;
        [SerializeField] private CanvasGroup mainOptions;
        [SerializeField] private SettingsMenu settings;
        [SerializeField] private GameObject exitConfirmation;
        [SerializeField] private Button cancelExitButton;
        [SerializeField] private Button confirmExitButton;

        [SerializeField] private AudioSource menuAudio;
        [SerializeField] private AudioClip confirmSound;

        private bool leaving;

        private void Awake()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            startGame.onClick.AddListener(StartGame);
            settingsButton.onClick.AddListener(OpenSettings);
            settings.BackButton.onClick.AddListener(CloseSettings);
            exitGame.onClick.AddListener(OpenExitConfirmation);
            cancelExitButton.onClick.AddListener(CancelExit);
            confirmExitButton.onClick.AddListener(ExitGame);
        }

        private void Start() => EventSystem.current.SetSelectedGameObject(startGame.gameObject);

        private void Update()
        {
            if (leaving || !(Keyboard.current?.escapeKey.wasPressedThisFrame == true
                || Gamepad.current?.buttonEast.wasPressedThisFrame == true))
                return;

            if (exitConfirmation.activeSelf)
                CancelExit();
            else if (settings.IsOpen)
                CloseSettings();
        }

        private void StartGame()
        {
            if (leaving || !mainOptions.interactable)
                return;

            leaving = true;
            StartCoroutine(ConfirmThenLeave(start: true));
        }

        private void OpenSettings()
        {
            if (leaving || !mainOptions.interactable)
                return;

            SetMainOptionsAvailable(false);
            settings.Show();
        }

        private void CloseSettings()
        {
            settings.Hide();
            SetMainOptionsAvailable(true);
            EventSystem.current.SetSelectedGameObject(settingsButton.gameObject);
        }

        private void OpenExitConfirmation()
        {
            if (leaving || !mainOptions.interactable)
                return;

            SetMainOptionsAvailable(false);
            exitConfirmation.SetActive(true);
            EventSystem.current.SetSelectedGameObject(cancelExitButton.gameObject);
        }

        private void CancelExit()
        {
            if (leaving || !exitConfirmation.activeSelf)
                return;

            exitConfirmation.SetActive(false);
            SetMainOptionsAvailable(true);
            EventSystem.current.SetSelectedGameObject(exitGame.gameObject);
        }

        private void ExitGame()
        {
            if (leaving || !exitConfirmation.activeSelf)
                return;

            leaving = true;
            StartCoroutine(ConfirmThenLeave(start: false));
        }

        private void SetMainOptionsAvailable(bool available)
        {
            mainOptions.interactable = available;
            mainOptions.blocksRaycasts = available;
        }

        private IEnumerator ConfirmThenLeave(bool start)
        {
            if (confirmSound != null)
            {
                menuAudio.PlayOneShot(confirmSound);
                yield return new WaitForSecondsRealtime(0.13f);
            }

            if (start)
            {
                SceneManager.LoadScene(MissionScene);
                yield break;
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
