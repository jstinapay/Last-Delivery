using LastDelivery.Player;
using UnityEngine;

namespace LastDelivery.Missions
{
    public enum MissionState
    {
        Active,
        Delivering,
        Complete
    }

    public enum DeliveryAvailability
    {
        OutsideZone,
        CheckpointLocked,
        BringMotorcycle,
        BringCargo,
        StopMotorcycle,
        Ready,
        RoadCombatLocked
    }

    [DefaultExecutionOrder(-5)]
    [DisallowMultipleComponent]
    public sealed class MissionManager : MonoBehaviour
    {
        public const string Objective = "Deliver the ammunition to the survivor camp.";

        [SerializeField] private PlayerHealth player;
        [SerializeField] private DeliveryPoint deliveryPoint;
        [SerializeField] private DeliveryCargo ammunition;
        [SerializeField] private MilitaryCheckpoint checkpoint;
        [SerializeField] private RoadEventDirector roadEvents;

        public RoadEventDirector RoadEvents => roadEvents;

        private PlayerMotorcycleRider rider;
        private MissionCutscenes cutscenes;

        public MilitaryCheckpoint Checkpoint => checkpoint;
        public MissionState State { get; private set; }
        internal bool CutscenePlaying => cutscenes != null && cutscenes.IsPlaying;
        internal bool TryBeginEncounter(Transform shot, string subtitle) =>
            cutscenes != null && cutscenes.TryBeginEncounter(shot, subtitle);
        internal void EndEncounter() => cutscenes?.EndEncounter();
        public DeliveryAvailability Availability { get; private set; }
        public bool PlayerIsAlive => player != null && player.IsAlive;
        public string InteractBinding => rider.InteractBinding;
        public int CampDistance => Mathf.RoundToInt(deliveryPoint.RoadDistanceFrom(player.transform.position));
        public bool CanShowMountPrompt => PlayerIsAlive && !rider.IsMounted && ammunition.IsLoaded
            && ammunition.Motorcycle.CanBoard
            && (ammunition.Motorcycle.Seat.position - player.transform.position).sqrMagnitude < 3.24f;

        private void Awake()
        {
            rider = player.GetComponent<PlayerMotorcycleRider>();
            cutscenes = GetComponent<MissionCutscenes>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f || State != MissionState.Active || CutscenePlaying || !PlayerIsAlive)
                return;

            Availability = GetAvailability();
            if (Availability == DeliveryAvailability.Ready && rider.TryConsumeInteraction())
            {
                State = MissionState.Delivering;
                if (cutscenes != null && cutscenes.isActiveAndEnabled)
                    cutscenes.BeginHandoff(ammunition.transform, deliveryPoint.CargoDropOff);
                else
                    FinishDelivery();
            }
        }

        private DeliveryAvailability GetAvailability()
        {
            if (!deliveryPoint.Contains(player.transform.position))
                return DeliveryAvailability.OutsideZone;

            if (checkpoint != null && !checkpoint.IsCleared)
                return DeliveryAvailability.CheckpointLocked;

            if (roadEvents != null && roadEvents.NextRequired != null)
                return DeliveryAvailability.RoadCombatLocked;

            var motorcycle = ammunition.Motorcycle;
            if (motorcycle == null || !deliveryPoint.Contains(motorcycle.transform.position)
                || (rider.IsMounted && rider.MountedMotorcycle != motorcycle))
                return DeliveryAvailability.BringMotorcycle;

            if (!ammunition.IsLoaded)
                return DeliveryAvailability.BringCargo;

            return motorcycle.CanExit ? DeliveryAvailability.Ready : DeliveryAvailability.StopMotorcycle;
        }

        internal void FinishDelivery()
        {
            if (State != MissionState.Delivering || !PlayerIsAlive)
                return;
            ammunition.UnloadAt(deliveryPoint.CargoDropOff);
            State = MissionState.Complete;
        }

        internal void CancelDelivery()
        {
            if (State == MissionState.Delivering)
                State = MissionState.Active;
        }
    }
}
