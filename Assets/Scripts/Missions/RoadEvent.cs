using System;
using LastDelivery.Combat;
using LastDelivery.Player;
using LastDelivery.Zombies;
using UnityEngine;

namespace LastDelivery.Missions
{
    [DisallowMultipleComponent]
    public sealed class RoadEvent : MonoBehaviour
    {
        public enum Encounter
        {
            SurvivorInDistress,
            OverturnedVehicle,
            RoadAmbush,
            BlockedRoad
        }

        [SerializeField] private Encounter encounter;
        [SerializeField] private GameObject encounterContents;
        [SerializeField] private ZombieAI[] enemies = Array.Empty<ZombieAI>();
        [SerializeField] private Transform interactionPoint;
        [SerializeField] private Transform bandagePickup;
        [SerializeField] private GameObject rewardProps;
        [SerializeField] private GameObject roadBarrier;
        [SerializeField, Min(0)] private int ammunitionReward;
        [SerializeField] private bool required;
        [SerializeField, Min(0)] private int minimumRounds;
        [SerializeField] private GameObject reinforcementGroup;
        [SerializeField] private Transform encounterShot;
        [SerializeField] private AudioClip barrierRelease;

        private const float ActivationRange = 56f;
        private const float MinimumActivationDistance = 26f;
        private const float PromptRange = 29f;
        private const float UseRange = 2.6f;
        private const float ShotgunUseRange = 1.2f;

        internal enum Reward { None, FirstAid, Bandages, PistolAmmo, Shotgun, ClearLane }

        private bool claimed;
        private bool reinforcementsArrived;
        private ZombieAI[] reinforcements = Array.Empty<ZombieAI>();
        private string completionMessage;
        private float messageUntil;

        public Encounter Kind => encounter;
        internal bool Required => required;
        internal bool IsCleared => claimed;
        internal bool HasCombat => IsActive && !claimed && EnemiesRemaining > 0;
        internal string Objective => encounter == Encounter.RoadAmbush ? "Secure the service yard" : "Clear the roadworks";
        internal string EncounterSubtitle => required ? Objective : encounter switch
        {
            Encounter.SurvivorInDistress => "Survivor in distress.",
            Encounter.OverturnedVehicle => "Zombies at the wreck.",
            Encounter.RoadAmbush => "Roadside ambush.",
            _ => "Road blocked. Use the marked shoulder."
        };
        internal Transform InteractionPoint => interactionPoint;
        internal Transform EncounterShot => encounterShot;
        public bool IsActive => encounterContents.activeSelf;
        private int EnemiesRemaining
        {
            get
            {
                int count = 0;
                foreach (ZombieAI enemy in reinforcementsArrived ? reinforcements : enemies)
                    if (enemy != null && enemy.State != ZombieState.Dead)
                        count++;
                return count;
            }
        }

        internal void ResetSite()
        {
            encounterContents.SetActive(false);
            if (reinforcementGroup != null)
            {
                reinforcementGroup.SetActive(false);
                reinforcements = reinforcementGroup.GetComponentsInChildren<ZombieAI>(true);
            }

            if (required)
            {
                RequirePlayerFinish(enemies);
                RequirePlayerFinish(reinforcements);
            }
        }

        private static void RequirePlayerFinish(ZombieAI[] group)
        {
            foreach (var enemy in group)
                if (enemy != null)
                    enemy.RequirePlayerFinish();
        }

        internal bool TryActivate(Vector3 playerPosition)
        {
            if (IsActive)
                return false;

            float distance = (transform.position - playerPosition).sqrMagnitude;
            float range = required ? 74f : ActivationRange;
            if (distance > range * range || (!required && distance < MinimumActivationDistance * MinimumActivationDistance))
                return false;

            encounterContents.SetActive(true);
            return true;
        }

        internal void CheckRoadworks(PistolWeapon pistol, PlayerHealth player, PlayerPistolCombat combat, FirstAidPouch pouch)
        {
            if (!required || encounter != Encounter.BlockedRoad || !IsActive || claimed || EnemiesRemaining > 0)
                return;

            if (reinforcementGroup != null && !reinforcementsArrived)
            {
                reinforcementsArrived = true;
                reinforcementGroup.SetActive(true);
                pistol.EnsureTotalAmmunition(minimumRounds);
                return;
            }

            Complete(Reward.ClearLane, player, pistol, combat, pouch);
        }

        internal void SupplyAmmunition(PistolWeapon pistol) => pistol.EnsureTotalAmmunition(minimumRounds);

        internal bool IsNearby(Vector3 playerPosition) =>
            IsActive && (transform.position - playerPosition).sqrMagnitude <= PromptRange * PromptRange;

        internal Reward GetReward(Vector3 position, bool mounted, PlayerHealth health, FirstAidPouch pouch)
        {
            if (!IsActive || mounted || claimed || EnemiesRemaining > 0 || (required && encounter == Encounter.BlockedRoad))
                return Reward.None;

            Reward choice = NearbyReward(position);
            if ((choice == Reward.FirstAid && pouch.HasKit)
                || (choice == Reward.Bandages && health.CurrentHealth >= health.MaximumHealth))
                return Reward.None;
            return choice;
        }

        private Reward NearbyReward(Vector3 position)
        {
            float primary = (interactionPoint.position - position).sqrMagnitude;
            float bandages = bandagePickup != null ? (bandagePickup.position - position).sqrMagnitude : float.PositiveInfinity;
            if (bandages < primary && bandages <= UseRange * UseRange)
                return Reward.Bandages;
            float range = encounter == Encounter.RoadAmbush ? ShotgunUseRange : UseRange;
            if (primary > range * range)
                return Reward.None;

            return encounter switch
            {
                Encounter.SurvivorInDistress => Reward.FirstAid,
                Encounter.RoadAmbush => Reward.Shotgun,
                Encounter.BlockedRoad => Reward.ClearLane,
                _ => Reward.PistolAmmo
            };
        }

        internal string GetPrompt(Vector3 position, bool mounted, PlayerHealth health, FirstAidPouch pouch)
        {
            if (claimed)
                return Time.time < messageUntil ? completionMessage : null;

            int remaining = EnemiesRemaining;
            if (required && remaining > 0)
            {
                string objective = reinforcementsArrived ? "Roadworks reinforcements" : Objective;
                return $"{objective}  •  {remaining} left";
            }

            if (remaining > 0)
                return encounter switch
                {
                    Encounter.SurvivorInDistress => "Survivor in distress. Clear the zombies to help.",
                    Encounter.OverturnedVehicle => "Zombies at the wreck. Pass wide or clear them for supplies.",
                    Encounter.RoadAmbush => "Roadside ambush. Keep moving or fight for supplies.",
                    _ => "Road blocked. Use the marked shoulder or stop and clear the lane."
                };

            Reward nearby = NearbyReward(position);
            if (mounted && nearby != Reward.None)
                return "Dismount to interact.";

            return nearby switch
            {
                Reward.FirstAid => pouch.HasKit ? "You already carry a first-aid kit." : "Take the first-aid kit (+25 HP when used)",
                Reward.Bandages => health.CurrentHealth == health.MaximumHealth
                    ? "Health full. Take the pistol rounds instead." : "Take bandages (+15 HP) instead of ammo",
                Reward.PistolAmmo => "Take 6 pistol rounds instead of bandages",
                Reward.Shotgun => "Take the sawed-off shotgun and 4 shells",
                Reward.ClearLane => "Move the barricade and take 4 pistol rounds",
                _ => encounter switch
                {
                    Encounter.SurvivorInDistress => "Approach the survivor on foot.",
                    Encounter.BlockedRoad => "Approach the barricade on foot to open the lane.",
                    Encounter.OverturnedVehicle => "Choose ammunition or bandages near the wreck.",
                    _ => "Approach the shotgun cache on foot."
                }
            };
        }

        internal void Complete(Reward reward, PlayerHealth player, PistolWeapon pistol, PlayerPistolCombat combat, FirstAidPouch pouch)
        {
            claimed = true;
            if (rewardProps != null)
                rewardProps.SetActive(false);

            switch (reward)
            {
                case Reward.FirstAid:
                    pouch.StoreKit();
                    completionMessage = "First-aid kit stowed. Use it on foot.";
                    break;
                case Reward.Bandages:
                    int restored = Mathf.Min(15, player.MaximumHealth - player.CurrentHealth);
                    player.RestoreHealth(restored);
                    completionMessage = $"Bandaged wounds. Restored {restored} HP.";
                    break;
                case Reward.Shotgun:
                    combat.UnlockShotgun();
                    OpenBarrier();
                    completionMessage = $"Shotgun collected. {combat.SwapBinding} swaps weapons on foot.";
                    break;
                case Reward.ClearLane:
                    OpenBarrier();
                    pistol.AddReserveRounds(ammunitionReward);
                    completionMessage = $"Lane clear. Added {ammunitionReward} pistol rounds.";
                    break;
                case Reward.PistolAmmo:
                    pistol.AddReserveRounds(ammunitionReward);
                    completionMessage = $"Added {ammunitionReward} pistol rounds.";
                    break;
            }

            messageUntil = Time.time + 3.8f;
        }

        private void OpenBarrier()
        {
            if (roadBarrier == null)
                return;

            if (barrierRelease != null)
                AudioSource.PlayClipAtPoint(barrierRelease, roadBarrier.transform.position, .8f);
            roadBarrier.SetActive(false);
        }
    }
}
