using UnityEngine;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(MotorcycleController))]
    public sealed class MotorcycleVisuals : MonoBehaviour
    {
        [SerializeField] private WheelCollider frontWheel;
        [SerializeField] private WheelCollider rearWheel;
        [SerializeField] private Transform frontWheelMesh;
        [SerializeField] private Transform rearWheelMesh;
        [SerializeField] private Transform chassisLean;
        [SerializeField] private Transform steeringAssembly;
        [SerializeField, Range(0f, 35f)] private float maximumLean = 17f;
        [SerializeField, Min(0.01f)] private float leanResponse = 8f;

        private MotorcycleController controller;
        private float lean;

        private void Awake()
        {
            controller = GetComponent<MotorcycleController>();
        }

        private void LateUpdate()
        {
            float speedFactor = Mathf.Clamp01(Mathf.Abs(controller.ForwardSpeed) / 7f);
            float desiredLean = frontWheel.isGrounded && rearWheel.isGrounded
                ? -maximumLean * Mathf.Clamp(frontWheel.steerAngle / 23f, -1f, 1f) * speedFactor
                : 0f;
            lean = Mathf.Lerp(lean, desiredLean, 1f - Mathf.Exp(-leanResponse * Time.deltaTime));
            chassisLean.localRotation = Quaternion.AngleAxis(lean, Vector3.forward);

            frontWheel.GetWorldPose(out Vector3 frontPosition, out Quaternion frontRotation);
            rearWheel.GetWorldPose(out Vector3 rearPosition, out Quaternion rearRotation);
            Quaternion steer = Quaternion.AngleAxis(frontWheel.steerAngle, Vector3.up);
            steeringAssembly.SetPositionAndRotation(frontPosition, chassisLean.rotation * steer);

            Vector3 frontHeading = transform.rotation * steer * Vector3.forward;
            frontWheelMesh.SetPositionAndRotation(frontPosition, Quaternion.AngleAxis(lean, frontHeading) * frontRotation);
            rearWheelMesh.SetPositionAndRotation(rearPosition, Quaternion.AngleAxis(lean, transform.forward) * rearRotation);
        }
    }
}
