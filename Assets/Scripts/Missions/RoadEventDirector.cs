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
        [SerializeField, Min(0)] private int eventsPerRun = 3;
        [SerializeField] private RoadEvent[] sites = Array.Empty<RoadEvent>();

        private RoadEvent[] selected;
        private PlayerMotorcycleRider rider;
        private PistolWeapon pistol;
        private PlayerPistolCombat combat;
        private FirstAidPouch pouch;

        public string Prompt { get; private set; }
        public bool ShowInteractKey { get; private set; }

        private void Awake()
        {
            rider = player.GetComponent<PlayerMotorcycleRider>();
            pistol = player.GetComponentInChildren<PistolWeapon>();
            combat = player.GetComponent<PlayerPistolCombat>();
            pouch = player.GetComponent<FirstAidPouch>();

            selected = (RoadEvent[])sites.Clone();
            foreach (var site in selected)
                site.ResetSite();

            int count = Mathf.Min(eventsPerRun, selected.Length);
            for (int i = 0; i < count; i++)
            {
                int next = Random.Range(i, selected.Length);
                (selected[i], selected[next]) = (selected[next], selected[i]);
            }
            Array.Resize(ref selected, count);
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

            Vector3 position = player.transform.position;
            RoadEvent nearest = null;
            float bestDistance = float.PositiveInfinity;
            foreach (var site in selected)
            {
                site.TryActivate(position);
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
                nearest.Complete(reward, player, pistol, combat, pouch);
                reward = RoadEvent.Reward.None;
            }

            Prompt = nearest.GetPrompt(position, rider.IsMounted, player, pouch);
            ShowInteractKey = reward != RoadEvent.Reward.None;
        }
    }
}
