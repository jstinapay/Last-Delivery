using System;
using LastDelivery.Combat;
using LastDelivery.Player;
using LastDelivery.Vehicles;
using LastDelivery.Zombies;
using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

namespace LastDelivery.Missions
{
    [DefaultExecutionOrder(-15)]
    [DisallowMultipleComponent]
    public sealed class MilitaryCheckpoint : MonoBehaviour
    {
        [Serializable]
        private sealed class Wave
        {
            public ZombieAI[] Enemies = Array.Empty<ZombieAI>();
        }

        [SerializeField] private PlayerHealth player;
        [SerializeField] private MotorcycleMount motorcycle;
        [SerializeField] private BoxCollider approach;
        [SerializeField] private BoxCollider combatArea;
        [SerializeField] private Transform entranceGate;
        [SerializeField] private Transform exitGate;
        [SerializeField] private Collider rearLock;
        [SerializeField, Min(1)] private int requiredKills = 15;
        [SerializeField, Min(1)] private int minimumTotalRounds = 38;
        [SerializeField, Min(0f)] private float waveInterval = 2.5f;
        [SerializeField] private Wave[] waves = Array.Empty<Wave>();

        [SerializeField] private SurvivorDefender[] defenders = Array.Empty<SurvivorDefender>();
        [SerializeField] private AudioSource radio;
        [SerializeField] private MilitaryEscort escort;
        public MilitaryEscort Escort => escort;
        [SerializeField] private AudioClip radioClick;
        [SerializeField] private MissionCutscenes cutscenes;
        [SerializeField] private Transform encounterShot;

        private const float GateTravel = 5.4f;
        private const float GateSpeed = 6f;

        private PlayerMotorcycleRider rider;
        private PistolWeapon pistol;
        private Vector3 entranceClosed;
        private Vector3 exitClosed;
        private bool entranceOpen;
        private bool started;
        private int activeWave = -1;
        private int totalEnemies;
        private float nextWaveAt;
        private float radioUntil;
        private bool radioPlayed;

        internal SurvivorDefender[] Defenders => defenders;
        public string RadioLine => Time.time >= radioUntil ? null
            : Time.time >= radioUntil - 3.5f ? "RADIO  •  Clear the road. We’ll cover you."
            : "RADIO  •  We’re being overrun at the checkpoint.";

        public int ClearedCount { get; private set; }
        public int RequiredKills => Mathf.Clamp(requiredKills, 1, Mathf.Max(1, totalEnemies));
        public bool IsCleared { get; private set; }
        public bool IsFighting => started && !IsCleared;
        public bool IsNearby => approach.bounds.Contains(player.transform.position)
            || combatArea.bounds.Contains(player.transform.position);
        public bool HasStarted => started;
        public bool IsBetweenWaves => IsFighting && nextWaveAt > Time.time;

        private void Awake()
        {
            rider = player.GetComponent<PlayerMotorcycleRider>();
            pistol = player.GetComponentInChildren<PistolWeapon>();
            entranceClosed = entranceGate.localPosition;
            exitClosed = exitGate.localPosition;
            rearLock.enabled = false;
            foreach (Wave wave in waves)
                foreach (ZombieAI enemy in wave.Enemies)
                    if (enemy != null)
                    {
                        enemy.gameObject.SetActive(false);
                        totalEnemies++;
                    }
        }

        private void Update()
        {
            if (Time.timeScale == 0f || !player.IsAlive)
                return;

#if UNITY_EDITOR
            if (!IsCleared && Keyboard.current?.digit8Key.wasPressedThisFrame == true)
            {
                JumpToConvoy();
                return;
            }
#endif

            if (!radioPlayed && IsNearby)
            {
                radioPlayed = true;
                radioUntil = Time.time + 7f;
                if (radio != null && radioClick != null)
                    radio.PlayOneShot(radioClick);
            }

            if (!started)
                UpdateEntry();
            else if (!IsCleared)
                UpdateCombat();

            if (Time.timeScale == 0f)
                return;

            MoveGate(entranceGate, entranceClosed, entranceOpen && !IsFighting);
            MoveGate(exitGate, exitClosed, IsCleared);
        }

        private void UpdateEntry()
        {
            Vector3 position = player.transform.position;
            entranceOpen = !rider.IsMounted
                && (approach.bounds.Contains(position) || combatArea.bounds.Contains(position));
            motorcycle.SetBoardingBlocked(entranceOpen);
            if (!entranceOpen || !combatArea.bounds.Contains(position)
                || Vector3.Dot(position - rearLock.transform.position, transform.forward) < 1.6f)
                return;

            started = true;
            rearLock.enabled = true;
            pistol.EnsureTotalAmmunition(minimumTotalRounds);
            nextWaveAt = Time.time + waveInterval;
        }

        private void UpdateCombat()
        {
            int cleared = 0;
            int remainingInWave = 0;
            for (int i = 0; i <= activeWave; i++)
                foreach (ZombieAI enemy in waves[i].Enemies)
                {
                    if (enemy == null)
                        continue;

                    if (enemy.State == ZombieState.Dead)
                        cleared++;
                    else if (i == activeWave)
                        remainingInWave++;
                }

            ClearedCount = cleared;
            if (ClearedCount >= RequiredKills)
            {
                ClearCheckpoint();
                return;
            }

            if (remainingInWave > 0 || activeWave + 1 >= waves.Length)
                return;

            if (nextWaveAt <= 0f)
                nextWaveAt = Time.time + waveInterval;
            if (Time.time < nextWaveAt)
                return;

            nextWaveAt = 0f;
            activeWave++;
            foreach (ZombieAI enemy in waves[activeWave].Enemies)
                if (enemy != null)
                    enemy.gameObject.SetActive(true);

            if (activeWave == 0)
                cutscenes?.TryBeginEncounter(encounterShot, "The first wave is here.");
        }

        private void ClearCheckpoint()
        {
            IsCleared = true;
            rearLock.enabled = false;
            motorcycle.SetBoardingBlocked(false);
            if (escort != null)
                escort.Deploy(Array.Exists(defenders, soldier => soldier != null && soldier.IsAlive));
        }

#if UNITY_EDITOR
        private void JumpToConvoy()
        {
            foreach (Wave wave in waves)
                foreach (ZombieAI enemy in wave.Enemies)
                    if (enemy != null)
                        enemy.gameObject.SetActive(false);

            Vector3 exit = exitGate.position + transform.forward * 6f;
            exit.y = transform.position.y;
            var bikeBody = motorcycle.GetComponent<Rigidbody>();
            bikeBody.position = exit;
            bikeBody.rotation = transform.rotation;
            bikeBody.linearVelocity = Vector3.zero;
            bikeBody.angularVelocity = Vector3.zero;

            if (!rider.IsMounted)
            {
                var capsule = player.GetComponent<CharacterController>();
                capsule.enabled = false;
                player.transform.SetPositionAndRotation(exit + transform.right + Vector3.up * .1f, transform.rotation);
                capsule.enabled = true;
                player.GetComponent<ThirdPersonPlayerController>().SetRiding(false);
            }

            started = true;
            radioPlayed = true;
            radioUntil = 0f;
            ClearedCount = RequiredKills;
            pistol.EnsureTotalAmmunition(minimumTotalRounds);
            ClearCheckpoint();
            exitGate.localPosition = exitClosed + Vector3.up * GateTravel;
        }
#endif

        internal ZombieAI FindCoverTarget(SurvivorDefender defender)
        {
            if (activeWave < 0)
                return null;

            ZombieAI nearest = null;
            float best = float.PositiveInfinity;
            foreach (var enemy in waves[activeWave].Enemies)
            {
                if (enemy == null || !enemy.CanReceiveCoverFire)
                    continue;

                float distance = (enemy.transform.position - defender.transform.position).sqrMagnitude;
                if (distance >= 27f * 27f)
                    continue;

                // Prefer an uncovered target when both posts can see the same enemies.
                foreach (var other in defenders)
                    if (other != null && other != defender && other.IsCovering(enemy))
                        distance += 27f * 27f;

                if (distance < best && defender.HasShot(enemy))
                {
                    best = distance;
                    nearest = enemy;
                }
            }
            return nearest;
        }

        private void OnDisable()
        {
            if (motorcycle != null)
                motorcycle.SetBoardingBlocked(false);
        }

        private static void MoveGate(Transform gate, Vector3 closedPosition, bool open)
        {
            Vector3 goal = closedPosition + (open ? Vector3.up * GateTravel : Vector3.zero);
            gate.localPosition = Vector3.MoveTowards(gate.localPosition, goal, GateSpeed * Time.deltaTime);
        }
    }
}
