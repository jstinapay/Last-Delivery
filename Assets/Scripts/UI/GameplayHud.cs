using LastDelivery.Combat;
using LastDelivery.Missions;
using LastDelivery.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastDelivery.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    public sealed class GameplayHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text healthValue;
        [SerializeField] private Image healthFill;
        [SerializeField] private Image damageFlash;
        [SerializeField] private GameObject ammoPanel;
        [SerializeField] private TMP_Text ammoValue;
        [SerializeField] private TMP_Text ammoTitle;
        [SerializeField] private TMP_Text firstAidStatus;
        [SerializeField] private GameObject objectivePanel;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private TMP_Text campDistance;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private GameObject keyTile;
        [SerializeField] private TMP_Text promptKey;
        [SerializeField] private GameObject speedPanel;
        [SerializeField] private TMP_Text speedValue;
        [SerializeField] private RectTransform crosshair;
        [SerializeField] private GameObject testDeathNotice;

        private const float FlashDuration = 0.36f;
        private static readonly Color NormalHealth = new Color(0.77f, 0.81f, 0.48f);
        private static readonly Color LowHealth = new Color(0.94f, 0.36f, 0.27f);

        private Canvas canvas;
        private PlayerHealth health;
        private PistolWeapon pistol;
        private FirstAidPouch firstAid;
        private PlayerPistolCombat combat;
        private PlayerMotorcycleRider rider;
        private MissionManager mission;
        private float flashEndsAt;

        private void Awake() => canvas = GetComponent<Canvas>();

        public void Bind(PlayerHealth player, MissionManager currentMission)
        {
            health = player;
            pistol = player.GetComponentInChildren<PistolWeapon>();
            firstAid = player.GetComponent<FirstAidPouch>();
            combat = player.GetComponent<PlayerPistolCombat>();
            rider = player.GetComponent<PlayerMotorcycleRider>();
            mission = currentMission;
            health.Damaged += FlashDamage;
            ammoPanel.SetActive(pistol != null);
        }

        public void SetVisible(bool visible) => canvas.enabled = visible;

        private void OnDestroy()
        {
            if (health != null)
                health.Damaged -= FlashDamage;
        }

        private void FlashDamage() => flashEndsAt = Time.unscaledTime + FlashDuration;

        private void LateUpdate()
        {
            if (!canvas.enabled || health == null)
                return;

            healthValue.SetText("{0} / {1}", (float)health.CurrentHealth, health.MaximumHealth);
            float remainingHealth = (float)health.CurrentHealth / health.MaximumHealth;
            healthFill.rectTransform.anchorMax = new Vector2(remainingHealth, 1f);
            healthFill.color = remainingHealth <= 0.25f ? LowHealth : NormalHealth;
            float flash = Mathf.Clamp01((flashEndsAt - Time.unscaledTime) / FlashDuration);
            damageFlash.color = new Color(0.7f, 0.04f, 0.025f, flash * 0.29f);

            var weapon = combat != null ? combat.EquippedWeapon : pistol;
            if (weapon != null)
            {
                if (ammoTitle != null)
                    ammoTitle.SetText(combat != null && combat.ShotgunEquipped ? "SHOTGUN" : "PISTOL");
                if (weapon.IsReloading)
                    ammoValue.SetText("RELOADING");
                else
                    ammoValue.SetText("{0} / {1}", (float)weapon.RoundsInMagazine, weapon.ReserveRounds);
            }

            bool mounted = rider != null && rider.IsMounted;
            if (firstAidStatus != null)
            {
                bool hasKit = firstAid != null && firstAid.HasKit && health.IsAlive;
                firstAidStatus.gameObject.SetActive(hasKit);
                if (hasKit)
                    firstAidStatus.SetText(mounted ? "FIRST AID  •  STOWED" : $"FIRST AID  •  {firstAid.Binding}");
            }
            speedPanel.SetActive(mounted && health.IsAlive);
            if (mounted)
                speedValue.SetText("{0:0} km/h", rider.MountedMotorcycle.SpeedInKph);

            crosshair.gameObject.SetActive(health.IsAlive && combat != null && combat.isActiveAndEnabled && combat.IsAiming);
            crosshair.localScale = mounted ? Vector3.one * 1.35f : Vector3.one;
            testDeathNotice.SetActive(mission == null && !health.IsAlive);
            UpdateObjective();
        }

        private void UpdateObjective()
        {
            bool showObjective = mission != null && health.IsAlive && mission.State == MissionState.Active;
            objectivePanel.SetActive(showObjective);
            if (showObjective)
            {
                var checkpoint = mission.Checkpoint;
                if (checkpoint != null && (checkpoint.IsFighting || checkpoint.IsNearby))
                {
                    objectiveText.SetText("Checkpoint Cleared: {0}/{1}", (float)checkpoint.ClearedCount, checkpoint.RequiredKills);
                    campDistance.SetText("CHECKPOINT");
                }
                else
                {
                    var roadObjective = mission.RoadEvents?.NextRequired;
                    objectiveText.SetText(checkpoint != null && checkpoint.IsCleared && roadObjective != null
                        ? roadObjective.Objective
                        : MissionManager.Objective);
                    campDistance.SetText("CAMP  {0} m", mission.CampDistance);
                }
            }

            if (mission != null && health.IsAlive && mission.State == MissionState.Delivering)
                SetPrompt("Unloading ammunition…");
            else if (showObjective)
            {
                var checkpoint = mission.Checkpoint;
                if (checkpoint != null && checkpoint.Escort != null && checkpoint.Escort.RadioLine != null
                    && !mission.CanShowMountPrompt && mission.Availability == DeliveryAvailability.OutsideZone
                    && mission.RoadEvents?.Prompt == null)
                {
                    SetPrompt(checkpoint.Escort.RadioLine);
                    return;
                }
                if (checkpoint != null && checkpoint.IsNearby
                    && (!checkpoint.IsCleared || !rider.IsMounted))
                {
                    if (checkpoint.RadioLine != null)
                        SetPrompt(checkpoint.RadioLine);
                    else if (checkpoint.IsFighting)
                        SetPrompt(checkpoint.IsBetweenWaves ? "Prepare for the next wave" : null);
                    else if (checkpoint.IsCleared)
                        SetPrompt(mission.CanShowMountPrompt ? "Mount motorcycle" : "Checkpoint open. Retrieve the motorcycle.",
                            mission.CanShowMountPrompt ? mission.InteractBinding : null);
                    else
                        SetPrompt(rider.IsMounted ? "Stop and dismount to enter" : "Enter on foot. Ammunition inside.");
                    return;
                }

                if (mission.RoadEvents != null && mission.RoadEvents.Prompt != null)
                {
                    SetPrompt(mission.RoadEvents.Prompt, mission.RoadEvents.ShowInteractKey ? mission.InteractBinding : null);
                    return;
                }

                switch (mission.Availability)
                {
                    case DeliveryAvailability.CheckpointLocked:
                        SetPrompt("Clear the military checkpoint before delivering.");
                        break;
                    case DeliveryAvailability.RoadCombatLocked:
                        SetPrompt("Clear the remaining road objective before delivering.");
                        break;
                    case DeliveryAvailability.Ready:
                        SetPrompt("Deliver ammunition", mission.InteractBinding);
                        break;
                    case DeliveryAvailability.BringMotorcycle:
                        SetPrompt("Bring the loaded motorcycle into the delivery zone.");
                        break;
                    case DeliveryAvailability.BringCargo:
                        SetPrompt("Bring the ammunition to the delivery zone.");
                        break;
                    case DeliveryAvailability.StopMotorcycle:
                        SetPrompt("Stop the motorcycle inside the delivery zone.");
                        break;
                    case DeliveryAvailability.OutsideZone when mission.CanShowMountPrompt:
                        SetPrompt("Mount motorcycle", mission.InteractBinding);
                        break;
                    default:
                        SetPrompt(null);
                        break;
                }
            }
            else
                SetPrompt(null);
        }

        private void SetPrompt(string message, string key = null)
        {
            promptPanel.SetActive(message != null);
            if (message == null)
                return;

            bool hasKey = !string.IsNullOrEmpty(key);
            keyTile.SetActive(hasKey);
            if (hasKey)
                promptKey.SetText(key);
            promptText.SetText(message);
            promptText.alignment = hasKey ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Midline;
            promptText.margin = hasKey ? new Vector4(56f, 0f, 12f, 0f) : new Vector4(12f, 0f, 12f, 0f);
        }
    }
}
