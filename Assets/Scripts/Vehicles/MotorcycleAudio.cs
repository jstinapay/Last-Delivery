using UnityEngine;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(MotorcycleController), typeof(MotorcycleInput))]
    public sealed class MotorcycleAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource engine;
        [SerializeField] private AudioSource tires;

        private MotorcycleController motorcycle;
        private MotorcycleInput controls;

        private void Awake()
        {
            motorcycle = GetComponent<MotorcycleController>();
            controls = GetComponent<MotorcycleInput>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            float motion = Mathf.InverseLerp(0.35f, 17f, Mathf.Abs(motorcycle.ForwardSpeed));
            float throttle = Mathf.Abs(controls.Drive);
            float response = 1f - Mathf.Exp(-6f * Time.deltaTime);
            engine.pitch = Mathf.Lerp(engine.pitch, 0.75f + motion * 0.65f + throttle * 0.28f, response);
            engine.volume = Mathf.Lerp(engine.volume, controls.HasDriver ? 0.24f + throttle * 0.11f : 0f, response);
            tires.volume = Mathf.Lerp(tires.volume, motion * 0.22f, response);
        }
    }
}
