using System;
using UnityEngine;

namespace LastDelivery.Combat
{
    public static class CombatNoise
    {
        public static event Action<Vector3, float> Emitted;

        public static void Emit(Vector3 position, float radius)
        {
            Emitted?.Invoke(position, radius);
        }
    }
}
