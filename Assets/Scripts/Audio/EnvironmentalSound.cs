using System.Collections;
using UnityEngine;

namespace LastDelivery.Audio
{
    [DisallowMultipleComponent]
    public sealed class EnvironmentalSound : MonoBehaviour
    {
        [SerializeField] private AudioSource emitter;

        private IEnumerator Start()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(5f, 12f));
                emitter.pitch = Random.Range(0.85f, 1.1f);
                emitter.Play();
            }
        }
    }
}
