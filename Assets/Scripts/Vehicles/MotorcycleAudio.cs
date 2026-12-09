using UnityEngine;

namespace LastDelivery.Vehicles
{
    [RequireComponent(typeof(MotorcycleController), typeof(MotorcycleInput))]
    public sealed class MotorcycleAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource engine;
        [SerializeField] private AudioSource ridingEngine;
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
            float idleLevel = controls.HasDriver ? 0.24f + throttle * 0.1f : 0f;
            float ridingBlend = ridingEngine != null ? Mathf.InverseLerp(0.08f, 0.72f, motion) : 0f;
            engine.pitch = Mathf.Lerp(engine.pitch, 0.9f + throttle * 0.21f, response);
            engine.volume = Mathf.Lerp(engine.volume, idleLevel * (1f - ridingBlend), response);
            if (ridingEngine != null)
            {
                ridingEngine.pitch = Mathf.Lerp(ridingEngine.pitch, 0.84f + motion * 0.34f + throttle * 0.09f, response);
                ridingEngine.volume = Mathf.Lerp(ridingEngine.volume, idleLevel * ridingBlend, response);
            }
            tires.volume = Mathf.Lerp(tires.volume, motion * 0.22f, response);
        }
    }
}
