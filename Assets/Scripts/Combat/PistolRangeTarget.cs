using UnityEngine;

namespace LastDelivery.Combat
{
    [RequireComponent(typeof(Renderer))]
    public sealed class PistolRangeTarget : MonoBehaviour, IDamageable
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock properties;
        private Renderer surface;
        private float flashEndsAt;

        public int Hits { get; private set; }
        public int DamageTaken { get; private set; }

        private void Awake()
        {
            surface = GetComponent<Renderer>();
            properties = new MaterialPropertyBlock();
            SetColor(new Color(0.76f, 0.42f, 0.13f));
        }

        public void TakeDamage(int damage, Vector3 point)
        {
            Hits++;
            DamageTaken += damage;
            flashEndsAt = Time.time + 0.15f;
            SetColor(Color.red);
        }

        private void Update()
        {
            if (flashEndsAt > 0f && Time.time >= flashEndsAt)
            {
                SetColor(new Color(0.76f, 0.42f, 0.13f));
                flashEndsAt = 0f;
            }
        }

        private void SetColor(Color color)
        {
            properties.SetColor(BaseColor, color);
            surface.SetPropertyBlock(properties);
        }
    }
}
