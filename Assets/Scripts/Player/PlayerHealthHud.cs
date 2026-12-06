using LastDelivery.Missions;
using LastDelivery.UI;
using UnityEngine;

namespace LastDelivery.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerHealth))]
    public sealed class PlayerHealthHud : MonoBehaviour
    {
        [SerializeField] private GameplayHud hudPrefab;

        private GameplayHud hud;

        private void Awake()
        {
            hud = Instantiate(hudPrefab);
            hud.Bind(GetComponent<PlayerHealth>(), FindAnyObjectByType<MissionManager>());
        }

        private void OnEnable() => hud.SetVisible(true);

        private void OnDisable()
        {
            if (hud != null)
                hud.SetVisible(false);
        }

        private void OnDestroy()
        {
            if (hud != null)
                Destroy(hud.gameObject);
        }

        public void SetVisible(bool visible) => hud.SetVisible(visible);
    }
}
