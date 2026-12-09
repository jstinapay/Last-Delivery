using System.Collections;
using LastDelivery.Combat;
using LastDelivery.Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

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
        Ready
    }

    [DefaultExecutionOrder(-5)]
    [DisallowMultipleComponent]
    public sealed class MissionManager : MonoBehaviour
    {
        public const string Objective = "Deliver the ammunition to the survivor camp.";

        [SerializeField] private PlayerHealth player;
        [SerializeField] private DeliveryPoint deliveryPoint;
        [SerializeField] private DeliveryCargo ammunition;
        [SerializeField] private CinemachineCamera handoffCamera;
        [SerializeField] private AudioClip unloadSound;
        [SerializeField] private MilitaryCheckpoint checkpoint;
        [SerializeField] private RoadEventDirector roadEvents;

        public RoadEventDirector RoadEvents => roadEvents;

        private const float CargoMoveStartsAt = 0.35f;
        private const float CargoMoveDuration = 1.05f;
        private const float SequenceDuration = 2.1f;

        private PlayerMotorcycleRider rider;

        public MilitaryCheckpoint Checkpoint => checkpoint;
        public MissionState State { get; private set; }
        public DeliveryAvailability Availability { get; private set; }
        public bool PlayerIsAlive => player != null && player.IsAlive;
        public string InteractBinding => rider.InteractBinding;
        public int CampDistance => Mathf.RoundToInt(deliveryPoint.RoadDistanceFrom(player.transform.position));
        public bool CanShowMountPrompt => PlayerIsAlive && !rider.IsMounted && ammunition.IsLoaded
            && ammunition.Motorcycle.CanBoard
            && (ammunition.Motorcycle.Seat.position - player.transform.position).sqrMagnitude < 3.24f;

        private void Awake() => rider = player.GetComponent<PlayerMotorcycleRider>();

        private void Update()
        {
            if (Time.timeScale == 0f || State != MissionState.Active || !PlayerIsAlive)
                return;

            Availability = GetAvailability();
            if (Availability == DeliveryAvailability.Ready && rider.TryConsumeInteraction())
                StartCoroutine(Deliver());
        }

        private DeliveryAvailability GetAvailability()
        {
            if (!deliveryPoint.Contains(player.transform.position))
                return DeliveryAvailability.OutsideZone;

            if (checkpoint != null && !checkpoint.IsCleared)
                return DeliveryAvailability.CheckpointLocked;

            var motorcycle = ammunition.Motorcycle;
            if (motorcycle == null || !deliveryPoint.Contains(motorcycle.transform.position)
                || (rider.IsMounted && rider.MountedMotorcycle != motorcycle))
                return DeliveryAvailability.BringMotorcycle;

            if (!ammunition.IsLoaded)
                return DeliveryAvailability.BringCargo;

            return motorcycle.CanExit ? DeliveryAvailability.Ready : DeliveryAvailability.StopMotorcycle;
        }

        private IEnumerator Deliver()
        {
            State = MissionState.Delivering;
            LockGameplayControls();

            PrioritySettings previousPriority = default;
            if (handoffCamera != null)
            {
                previousPriority = handoffCamera.Priority;
                handoffCamera.Priority = 100;
            }

            var cargo = ammunition.transform;
            var destination = deliveryPoint.CargoDropOff;
            Vector3 startPosition = cargo.position;
            Quaternion startRotation = cargo.rotation;
            Vector3 loadedPosition = cargo.localPosition;
            Quaternion loadedRotation = cargo.localRotation;
            bool unloaded = false;

            for (float elapsed = 0f; elapsed < SequenceDuration; elapsed += Time.deltaTime)
            {
                if (!PlayerIsAlive)
                    break;

                if (!unloaded)
                {
                    float t = Mathf.Clamp01((elapsed - CargoMoveStartsAt) / CargoMoveDuration);
                    float blend = Mathf.SmoothStep(0f, 1f, t);
                    Vector3 lift = Vector3.up * (Mathf.Sin(Mathf.PI * t) * 0.8f);
                    cargo.SetPositionAndRotation(Vector3.Lerp(startPosition, destination.position, blend) + lift,
                        Quaternion.Slerp(startRotation, destination.rotation, blend));

                    if (t >= 1f)
                    {
                        ammunition.UnloadAt(destination);
                        if (unloadSound != null)
                            AudioSource.PlayClipAtPoint(unloadSound, destination.position, 0.8f);
                        unloaded = true;
                    }
                }

                yield return null;
            }

            if (!PlayerIsAlive)
            {
                if (!unloaded)
                    cargo.SetLocalPositionAndRotation(loadedPosition, loadedRotation);
                if (handoffCamera != null)
                    handoffCamera.Priority = previousPriority;
                State = MissionState.Active;
                yield break;
            }

            if (!unloaded)
                ammunition.UnloadAt(destination);

            State = MissionState.Complete;
        }

        private void LockGameplayControls()
        {
            if (rider.IsMounted)
                rider.MountedMotorcycle.StopDriving(rider);

            rider.enabled = false;
            if (player.TryGetComponent<ThirdPersonCameraOrbit>(out var orbit))
                orbit.enabled = false;
            if (player.TryGetComponent<PlayerPistolCombat>(out var pistol))
                pistol.enabled = false;
            player.GetComponent<PlayerInput>().DeactivateInput();
        }
    }
}
