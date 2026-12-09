using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastDelivery.UI
{
    public sealed class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Button displayModeButton;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text volumeValue;
        [SerializeField] private TMP_Text sensitivityValue;
        [SerializeField] private TMP_Text displayModeValue;

        internal Button BackButton => backButton;
        internal bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            volumeSlider.onValueChanged.AddListener(SetVolume);
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
            displayModeButton.onClick.AddListener(ToggleDisplayMode);
        }

        internal void Show()
        {
            gameObject.SetActive(true);
            volumeSlider.SetValueWithoutNotify(Mathf.RoundToInt(AudioListener.volume * 100f));
            sensitivitySlider.SetValueWithoutNotify(Mathf.RoundToInt(GameSettings.LookSensitivity * 100f));
            volumeValue.text = Percentage(volumeSlider.value);
            sensitivityValue.text = Percentage(sensitivitySlider.value);
            RefreshDisplayMode();
            EventSystem.current.SetSelectedGameObject(volumeSlider.gameObject);
        }

        internal void Hide()
        {
            PlayerPrefs.Save();
            gameObject.SetActive(false);
        }

        private void SetVolume(float percent)
        {
            GameSettings.SetVolume(percent * .01f);
            volumeValue.text = Percentage(percent);
        }

        private void SetSensitivity(float percent)
        {
            GameSettings.SetLookSensitivity(percent * .01f);
            sensitivityValue.text = Percentage(percent);
        }

        private void ToggleDisplayMode()
        {
            GameSettings.ToggleDisplayMode();
            RefreshDisplayMode();
        }

        private void RefreshDisplayMode() =>
            displayModeValue.text = GameSettings.Fullscreen ? "Borderless Fullscreen" : "Windowed";

        private static string Percentage(float value) => $"{Mathf.RoundToInt(value)}%";
    }
}
