using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(MotorcycleController), typeof(MotorcycleInput))]
    public sealed class MotorcycleMount : MonoBehaviour
    {
        [SerializeField] private Transform seat;
        [SerializeField] private Transform dismountLeft;
        [SerializeField] private Transform dismountRight;
        [SerializeField] private CinemachineCamera ridingCamera;

        internal static readonly List<MotorcycleMount> Active = new();
        public Transform Seat => seat;
        public Transform DismountLeft => dismountLeft;
        public Transform DismountRight => dismountRight;
        public float SpeedInKph => Mathf.Abs(controller.ForwardSpeed) * 3.6f;
        internal float ForwardSpeed => controller.ForwardSpeed;
        internal CinemachineCamera RidingCamera => ridingCamera;

        private MotorcycleController controller;
        private MotorcycleInput controls;
        private Component rider;
        private bool boardingBlocked;
        private PrioritySettings previousPriority;

        internal bool CanBoard => !boardingBlocked && rider == null && controller.IsStoppedOnGround;
        internal bool CanExit => controller.IsStoppedOnGround;

        private void Awake()
        {
            controller = GetComponent<MotorcycleController>();
            controls = GetComponent<MotorcycleInput>();
        }

        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);

        internal void SetBoardingBlocked(bool blocked) => boardingBlocked = blocked;

        internal void SetControlsSuspended(bool suspended) => controls.Suspended = suspended;

        internal bool TryBoard(Component candidate, Keyboard keyboard, int cameraPriority)
        {
            if (!CanBoard)
                return false;

            rider = candidate;
            controls.BeginRiding(keyboard);
            previousPriority = ridingCamera.Priority;
            ridingCamera.Priority = cameraPriority;
            return true;
        }

        internal void StopDriving(Component candidate)
        {
            if (rider == candidate)
                controls.EndRiding();
        }

        internal void Release(Component candidate)
        {
            if (rider != candidate)
                return;

            controls.EndRiding();
            ridingCamera.Priority = previousPriority;
            rider = null;
        }
    }
}
