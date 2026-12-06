using UnityEngine;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(Rigidbody), typeof(MotorcycleInput))]
    public sealed class MotorcycleController : MonoBehaviour
    {
        [Header("Wheels")]
        [SerializeField] private WheelCollider frontWheel;
        [SerializeField] private WheelCollider rearWheel;

        [Header("Drive")]
        [SerializeField, Min(0.1f)] private float topSpeed = 18f;
        [SerializeField, Min(0.1f)] private float reverseTopSpeed = 4f;
        [SerializeField, Min(0)] private float driveTorque = 400f;
        [SerializeField, Min(0)] private float reverseTorque = 170f;
        [SerializeField, Min(0)] private float serviceBrakeTorque = 650f;
        [SerializeField, Min(0)] private float serviceBrakeAssist = 4.8f;
        [SerializeField, Min(0)] private float handbrakeTorque = 780f;
        [SerializeField, Min(0)] private float parkingBrakeTorque = 150f;

        [Header("Handling")]
        [SerializeField, Range(0f, 50f)] private float lowSpeedSteeringAngle = 31f;
        [SerializeField, Range(0f, 50f)] private float highSpeedSteeringAngle = 12f;
        [SerializeField, Min(1f)] private float steeringDegreesPerSecond = 125f;
        [SerializeField, Min(0f)] private float lateralGrip = 2.5f;

        private const float ChangeDirectionSpeed = 0.6f;
        private const float ParkingSpeed = 0.25f;

        private Rigidbody chassis;
        private MotorcycleInput controls;

        public float ForwardSpeed { get; private set; }
        internal bool IsStoppedOnGround => frontWheel.isGrounded && rearWheel.isGrounded
            && chassis.linearVelocity.sqrMagnitude <= ChangeDirectionSpeed * ChangeDirectionSpeed;

        private void Awake()
        {
            chassis = GetComponent<Rigidbody>();
            controls = GetComponent<MotorcycleInput>();
        }

        private void Start()
        {
            frontWheel.ConfigureVehicleSubsteps(5f, 7, 4);
        }

        private void FixedUpdate()
        {
            Vector3 velocity = chassis.linearVelocity;
            ForwardSpeed = Vector3.Dot(velocity, transform.forward);
            float steeringLimit = Mathf.Lerp(lowSpeedSteeringAngle, highSpeedSteeringAngle,
                Mathf.Clamp01(Mathf.Abs(ForwardSpeed) / topSpeed));
            frontWheel.steerAngle = Mathf.MoveTowards(frontWheel.steerAngle, controls.Steer * steeringLimit,
                steeringDegreesPerSecond * Time.fixedDeltaTime);

            bool handbrake = controls.Handbrake;
            ApplyDrive(controls.Drive, handbrake, velocity);
            if (frontWheel.isGrounded || rearWheel.isGrounded)
            {
                float slideSpeed = Vector3.Dot(velocity, transform.right);
                float grip = handbrake ? lateralGrip * 0.35f : lateralGrip;
                chassis.AddForce(-transform.right * slideSpeed * grip, ForceMode.Acceleration);
            }
        }

        private void ApplyDrive(float drive, bool handbrake, Vector3 velocity)
        {
            rearWheel.motorTorque = 0f;
            frontWheel.brakeTorque = 0f;
            rearWheel.brakeTorque = 0f;

            if (handbrake)
            {
                frontWheel.brakeTorque = handbrakeTorque * 0.15f;
                rearWheel.brakeTorque = handbrakeTorque;
                return;
            }

            if (Mathf.Abs(drive) < 0.01f)
            {
                float brake = velocity.sqrMagnitude < ParkingSpeed * ParkingSpeed ? parkingBrakeTorque : 0f;
                frontWheel.brakeTorque = brake;
                rearWheel.brakeTorque = brake;
                return;
            }

            float speedInRequestedDirection = ForwardSpeed * Mathf.Sign(drive);
            if (speedInRequestedDirection < -ChangeDirectionSpeed)
            {
                frontWheel.brakeTorque = serviceBrakeTorque;
                rearWheel.brakeTorque = serviceBrakeTorque * 0.75f;
                if (frontWheel.isGrounded || rearWheel.isGrounded)
                {
                    // Make the initial lever response consistent while tire braking builds up.
                    float limit = serviceBrakeAssist * Time.fixedDeltaTime;
                    float speedChange = Mathf.Clamp(ForwardSpeed, -limit, limit);
                    chassis.AddForce(-transform.forward * speedChange, ForceMode.VelocityChange);
                }
                return;
            }

            bool forward = drive > 0f;
            float speedLimit = forward ? topSpeed : reverseTopSpeed;
            float maxTorque = forward ? driveTorque : reverseTorque;
            float remainingTorque = Mathf.Clamp01((speedLimit - speedInRequestedDirection) / (speedLimit * 0.16f));
            rearWheel.motorTorque = drive * maxTorque * remainingTorque;
        }

        private void OnDisable()
        {
            rearWheel.motorTorque = 0f;
            frontWheel.brakeTorque = parkingBrakeTorque;
            rearWheel.brakeTorque = parkingBrakeTorque;
        }
    }
}
