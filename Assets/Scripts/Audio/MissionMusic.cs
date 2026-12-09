using LastDelivery.Missions;
using LastDelivery.Player;
using LastDelivery.Zombies;
using UnityEngine;

namespace LastDelivery.Audio
{
    [DisallowMultipleComponent]
    public sealed class MissionMusic : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField] private MissionCutscenes cutscenes;
        [SerializeField] private PlayerHealth player;
        [SerializeField] private Transform campApproachHorde;
        [SerializeField] private AudioSource opening, ride, combat;

        private const float MusicLevel = .22f;
        private const float RadioLevel = .36f;
        private const float CampThreatRange = 36f;
        private ZombieAI[] campEnemies;

        private void Awake()
        {
            opening.volume = 0f;
            ride.volume = 0f;
            combat.volume = 0f;
            campEnemies = campApproachHorde.GetComponentsInChildren<ZombieAI>(true);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || AudioListener.pause)
                return;

            var checkpoint = mission.Checkpoint;
            var escort = checkpoint != null ? checkpoint.Escort : null;
            bool playingMission = player.IsAlive && mission.State == MissionState.Active;
            bool fighting = playingMission && ((checkpoint != null && checkpoint.IsFighting)
                || (mission.RoadEvents != null && mission.RoadEvents.HasNearbyRequiredCombat(player.transform.position))
                || IsCampHordeAttacking(player.transform.position));
            bool ridingScore = playingMission && escort != null && escort.HasDeployed && !fighting;
            bool radio = cutscenes.IsRadioCueActive || (checkpoint != null && checkpoint.RadioLine != null)
                || (escort != null && escort.RadioLine != null);

            float level = MusicLevel * (radio ? RadioLevel : 1f);
            float blend = 1f - Mathf.Exp(-(radio ? 10f : 3.5f) * Time.deltaTime);
            Fade(opening, playingMission && !fighting && !ridingScore ? level : 0f, blend);
            Fade(ride, ridingScore ? level : 0f, blend);
            Fade(combat, fighting ? level * .91f : 0f, blend);
        }

        private bool IsCampHordeAttacking(Vector3 position)
        {
            foreach (var enemy in campEnemies)
                if (enemy != null && enemy.isActiveAndEnabled
                    && (enemy.State is ZombieState.ChasePlayer or ZombieState.AttackPlayer)
                    && (enemy.transform.position - position).sqrMagnitude < CampThreatRange * CampThreatRange)
                    return true;

            return false;
        }

        private static void Fade(AudioSource source, float target, float blend)
        {
            if (target > 0f && !source.isPlaying)
                source.Play();

            source.volume = Mathf.Lerp(source.volume, target, blend);
            if (target == 0f && source.volume < .005f && source.isPlaying)
            {
                source.Stop();
                source.volume = 0f;
            }
        }
    }
}
