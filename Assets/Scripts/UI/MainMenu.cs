using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDelivery.UI
{
    public sealed class MainMenu : MonoBehaviour
    {
        internal const string SceneName = "MainMenu";
        internal const string MissionScene = "FinalDelivery";

        [SerializeField] private Button startGame;
        [SerializeField] private Button exitGame;

        private bool leaving;

        private void Awake()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            startGame.onClick.AddListener(StartGame);
            exitGame.onClick.AddListener(ExitGame);
        }

        private void Start() => EventSystem.current.SetSelectedGameObject(startGame.gameObject);

        private void StartGame()
        {
            if (leaving)
                return;

            leaving = true;
            SceneManager.LoadScene(MissionScene);
        }

        private void ExitGame()
        {
            if (leaving)
                return;

            leaving = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
