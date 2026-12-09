using UnityEngine;

namespace LastDelivery.UI
{
    internal static class GameSettings
    {
        private const string VolumeKey = "Settings.MasterVolume";
        private const string SensitivityKey = "Settings.LookSensitivity";
        private const string FullscreenKey = "Settings.Fullscreen";

        internal static float LookSensitivity { get; private set; } = 1f;
        internal static bool Fullscreen { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            LookSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 1f), .5f, 2f);
            Fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) != 0;
            if (PlayerPrefs.HasKey(FullscreenKey))
                ApplyDisplayMode();
        }

        internal static void SetVolume(float volume)
        {
            AudioListener.volume = volume;
            PlayerPrefs.SetFloat(VolumeKey, volume);
        }

        internal static void SetLookSensitivity(float sensitivity)
        {
            LookSensitivity = sensitivity;
            PlayerPrefs.SetFloat(SensitivityKey, sensitivity);
        }

        internal static void ToggleDisplayMode()
        {
            Fullscreen = !Fullscreen;
            ApplyDisplayMode();
            PlayerPrefs.SetInt(FullscreenKey, Fullscreen ? 1 : 0);
        }

        private static void ApplyDisplayMode() =>
            Screen.fullScreenMode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }
}
