using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Enemies.Experimental
{
    [Serializable]
    public class ExperimentalSpawnEntry
    {
        public ExperimentalEnemyBase enemyPrefab;
        [Min(0)] public int count = 1;
        [Min(0f)] public float delayBetweenSpawns = 0.5f;
    }

    [Serializable]
    public class ExperimentalWave
    {
        public string waveName = "Wave 1";
        public List<ExperimentalSpawnEntry> entries = new List<ExperimentalSpawnEntry>();
        [Min(0f)] public float delayBeforeNextWave = 3f;
    }

    [RequireComponent(typeof(EnemyRegistry))]
    public class ExperimentalWaveSpawner : MonoBehaviour
    {
        [Header("Spawn Setup")]
        [SerializeField] private Transform[] spawnPoints;
        [Tooltip("Optional. Leave blank to let enemies auto-find Player tag or Main Camera.")]
        [SerializeField] private Transform targetOverride;
        [SerializeField] private float navMeshSampleRadius = 3f;
        [SerializeField] private List<ExperimentalWave> waves = new List<ExperimentalWave>();

        [Header("Wave Control")]
        [SerializeField] private bool startAutomatically = true;
        [SerializeField] private bool loopWaves;

        private EnemyRegistry registry;
        private Coroutine waveRoutine;
        private int currentWaveIndex;
        private bool isRunning;

        public int CurrentWaveNumber => currentWaveIndex + 1;
        public int AliveEnemyCount => registry != null ? registry.ActiveCount : 0;

        public event Action<int, string> WaveStarted;
        public event Action<int, string> WaveCompleted;
        public event Action AllWavesCompleted;

        private void Awake()
        {
            registry = GetComponent<EnemyRegistry>();
        }

        private void Start()
        {
            if (startAutomatically)
                StartWaves();
        }

        public void StartWaves()
        {
            if (isRunning)
                return;

            if (waves == null || waves.Count == 0)
            {
                Debug.LogWarning("ExperimentalWaveSpawner has no waves configured.", this);
                return;
            }

            isRunning = true;
            currentWaveIndex = 0;
            waveRoutine = StartCoroutine(RunWaves());
        }

        public void StopWaves()
        {
            if (waveRoutine != null)
                StopCoroutine(waveRoutine);

            waveRoutine = null;
            isRunning = false;
        }

        private IEnumerator RunWaves()
        {
            while (currentWaveIndex < waves.Count)
            {
                ExperimentalWave wave = waves[currentWaveIndex];
                WaveStarted?.Invoke(CurrentWaveNumber, wave.waveName);

                yield return SpawnWave(wave);

                while (registry.ActiveCount > 0)
                {
                    registry.PruneNulls();
                    yield return null;
                }

                WaveCompleted?.Invoke(CurrentWaveNumber, wave.waveName);
                currentWaveIndex++;

                if (currentWaveIndex < waves.Count)
                {
                    yield return new WaitForSeconds(wave.delayBeforeNextWave);
                }
                else if (loopWaves)
                {
                    currentWaveIndex = 0;
                    yield return new WaitForSeconds(wave.delayBeforeNextWave);
                }
            }

            isRunning = false;
            waveRoutine = null;
            AllWavesCompleted?.Invoke();
        }

        private IEnumerator SpawnWave(ExperimentalWave wave)
        {
            if (wave?.entries == null)
                yield break;

            foreach (ExperimentalSpawnEntry entry in wave.entries)
            {
                if (entry == null || entry.enemyPrefab == null)
                    continue;

                for (int i = 0; i < entry.count; i++)
                {
                    if (!TryGetValidSpawnPose(out Vector3 spawnPos, out Quaternion spawnRot))
                    {
                        Debug.LogWarning("ExperimentalWaveSpawner found no valid NavMesh spawn point.", this);
                        continue;
                    }

                    ExperimentalEnemyBase enemy = Instantiate(entry.enemyPrefab, spawnPos, spawnRot);
                    if (enemy != null)
                    {
                        if (targetOverride != null)
                            enemy.SetTarget(targetOverride);

                        registry.Register(enemy);
                    }

                    if (entry.delayBetweenSpawns > 0f)
                        yield return new WaitForSeconds(entry.delayBetweenSpawns);
                }
            }
        }

        private bool TryGetValidSpawnPose(out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;

            if (spawnPoints == null || spawnPoints.Length == 0)
                return false;

            List<Transform> valid = new List<Transform>();
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                    valid.Add(point);
            }

            if (valid.Count == 0)
                return false;

            Transform chosen = valid[UnityEngine.Random.Range(0, valid.Count)];
            rotation = chosen.rotation;

            if (NavMesh.SamplePosition(chosen.position, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
            {
                position = hit.position;
                return true;
            }

            return false;
        }
    }
}