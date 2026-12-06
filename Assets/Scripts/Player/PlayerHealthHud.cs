using UnityEngine;

namespace LastDelivery.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerHealth))]
    public sealed class PlayerHealthHud : MonoBehaviour
    {
        private const float FlashDuration = 0.36f;
        private static readonly Color PanelColor = new Color(0.04f, 0.05f, 0.04f, 0.88f);
        private static readonly Color TrackColor = new Color(0.2f, 0.22f, 0.19f);
        private static readonly Color HealthColor = new Color(0.55f, 0.72f, 0.37f);
        private static readonly Color LowHealthColor = new Color(0.85f, 0.22f, 0.18f);

        private PlayerHealth health;
        private GUIStyle healthLabel;
        private GUIStyle deathLabel;
        private float flashEndsAt;

        private void Awake() => health = GetComponent<PlayerHealth>();

        private void OnEnable() => health.Damaged += FlashDamage;

        private void OnDisable()
        {
            health.Damaged -= FlashDamage;
            flashEndsAt = 0f;
        }

        private void FlashDamage() => flashEndsAt = Time.unscaledTime + FlashDuration;

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            healthLabel ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            deathLabel ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            float scale = Mathf.Clamp(Mathf.Min(Screen.width / 1280f, Screen.height / 720f), 0.75f, 1.75f);
            healthLabel.fontSize = Mathf.RoundToInt(13f * scale);
            deathLabel.fontSize = Mathf.RoundToInt(29f * scale);

            int previousDepth = GUI.depth;
            Color previousColor = GUI.color;
            GUI.depth = 1;
            GUI.color = Color.white;

            float flash = Mathf.Clamp01((flashEndsAt - Time.unscaledTime) / FlashDuration);
            if (flash > 0f)
                DrawRect(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.72f, 0.04f, 0.025f, 0.3f * flash));

            DrawRect(new Rect(24f * scale, 24f * scale, 196f * scale, 50f * scale), PanelColor);
            var track = new Rect(36f * scale, 53f * scale, 172f * scale, 9f * scale);
            DrawRect(track, TrackColor);
            float fraction = (float)health.CurrentHealth / health.MaximumHealth;
            if (fraction > 0f)
            {
                track.width *= fraction;
                DrawRect(track, fraction <= 0.25f ? LowHealthColor : HealthColor);
            }
            GUI.Label(new Rect(35f * scale, 29f * scale, 168f * scale, 23f * scale),
                $"HEALTH  {health.CurrentHealth} / {health.MaximumHealth}", healthLabel);

            if (!health.IsAlive)
            {
                var status = new Rect((Screen.width - 246f * scale) * 0.5f,
                    (Screen.height - 56f * scale) * 0.5f, 246f * scale, 56f * scale);
                DrawRect(status, PanelColor);
                GUI.Label(status, "YOU DIED", deathLabel);
            }

            GUI.color = previousColor;
            GUI.depth = previousDepth;
        }

        private static void DrawRect(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
