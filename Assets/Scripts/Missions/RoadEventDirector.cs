using System;
using LastDelivery.Combat;
using LastDelivery.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LastDelivery.Missions
{
    [DefaultExecutionOrder(-4)]
    [DisallowMultipleComponent]
    public sealed class RoadEventDirector : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField] private PlayerHealth player;
        [SerializeField, Min(0)] private int optionalEventsPerRun = 2;
        [SerializeField] private RoadEvent[] sites = Array.Empty<RoadEvent>();

        private RoadEvent[] selected;
        private PlayerMotorcycleRider rider;
        private PistolWeapon pistol;
        private PlayerPistolCombat combat;
        private FirstAidPouch pouch;

        public string Prompt { get; private set; }
        public bool ShowInteractKey { get; private set; }

        internal bool HasNearbyRequiredCombat(Vector3 position)
        {
            foreach (var site in selected)
                if (site.Required && (site.transform.position - position).sqrMagnitude <= 42f * 42f && site.HasCombat)
                    return true;
            return false;
        }

        internal RoadEvent NextRequired
        {
            get
            {
                foreach (var site in selected)
                    if (site.Required && !site.IsCleared)
                        return site;
                return null;
            }
        }

        private void Awake()
        {
            rider = player.GetComponent<PlayerMotorcycleRider>();
            pistol = player.GetComponentInChildren<PistolWeapon>();
            combat = player.GetComponent<PlayerPistolCombat>();
            pouch = player.GetComponent<FirstAidPouch>();

            var required = Array.FindAll(sites, site => site != null && site.Required);
            var optional = Array.FindAll(sites, site => site != null && !site.Required);
            foreach (var site in sites)
                if (site != null)
                    site.ResetSite();

            int count = Mathf.Min(optionalEventsPerRun, optional.Length);
            for (int i = 0; i < count; i++)
            {
                int next = Random.Range(i, optional.Length);
                (optional[i], optional[next]) = (optional[next], optional[i]);
            }

            selected = new RoadEvent[required.Length + count];
            required.CopyTo(selected, 0);
            Array.Copy(optional, 0, selected, required.Length, count);
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            Prompt = null;
            ShowInteractKey = false;
            if (!player.IsAlive || mission.State != MissionState.Active || mission.CutscenePlaying
                || (mission.Checkpoint != null && (mission.Checkpoint.IsNearby || mission.Checkpoint.IsFighting)))
                return;

            if (combat.IsPickingUpShotgun)
            {
                Prompt = "Picking up shotgun…";
                return;
            }

            Vector3 position = player.transform.position;
            RoadEvent nearest = null;
            float bestDistance = float.PositiveInfinity;
            foreach (var site in selected)
            {
                if (site.TryActivate(position))
                {
                    if (site.Required)
                        site.SupplyAmmunition(pistol);
                    if (mission.TryBeginEncounter(site.EncounterShot, site.EncounterSubtitle))
                        return;
                }
                site.CheckRoadworks(pistol, player, combat, pouch);
                if (!site.IsNearby(position))
                    continue;

                float distance = (site.transform.position - position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    nearest = site;
                    bestDistance = distance;
                }
            }

            if (nearest == null)
                return;

            var reward = nearest.GetReward(position, rider.IsMounted, player, pouch);
            if (reward != RoadEvent.Reward.None && rider.TryConsumeInteraction())
            {
                if (reward == RoadEvent.Reward.Shotgun)
                {
                    var site = nearest;
                    if (combat.TryStartShotgunPickup(site.InteractionPoint,
                        () => site.Complete(RoadEvent.Reward.Shotgun, player, pistol, combat, pouch)))
                    {
                        Prompt = "Picking up shotgun…";
                        return;
                    }
                }
                else
                    nearest.Complete(reward, player, pistol, combat, pouch);

                reward = RoadEvent.Reward.None;
            }

            Prompt = nearest.GetPrompt(position, rider.IsMounted, player, pouch);
            ShowInteractKey = reward != RoadEvent.Reward.None;
        }
    }
}
