using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies.Experimental
{
    public class EnemyRegistry : MonoBehaviour
    {
        private readonly HashSet<ExperimentalEnemyBase> activeEnemies =
            new HashSet<ExperimentalEnemyBase>();

        public int ActiveCount => activeEnemies.Count;
        public IReadOnlyCollection<ExperimentalEnemyBase> ActiveEnemies => activeEnemies;

        public event Action<ExperimentalEnemyBase> EnemyRegistered;
        public event Action<ExperimentalEnemyBase> EnemyUnregistered;
        public event Action AllEnemiesCleared;

        public void Register(ExperimentalEnemyBase enemy)
        {
            if (enemy == null || !activeEnemies.Add(enemy))
                return;

            enemy.Removed += HandleEnemyRemoved;
            EnemyRegistered?.Invoke(enemy);
        }

        public void Unregister(ExperimentalEnemyBase enemy)
        {
            if (enemy == null)
                return;

            enemy.Removed -= HandleEnemyRemoved;

            if (activeEnemies.Remove(enemy))
            {
                EnemyUnregistered?.Invoke(enemy);

                if (activeEnemies.Count == 0)
                    AllEnemiesCleared?.Invoke();
            }
        }

        public void PruneNulls()
        {
            int before = activeEnemies.Count;
            activeEnemies.RemoveWhere(e => e == null);

            if (before > 0 && activeEnemies.Count == 0)
                AllEnemiesCleared?.Invoke();
        }

        private void HandleEnemyRemoved(ExperimentalEnemyBase enemy)
        {
            Unregister(enemy);
        }

        private void OnDestroy()
        {
            foreach (ExperimentalEnemyBase enemy in activeEnemies)
            {
                if (enemy != null)
                    enemy.Removed -= HandleEnemyRemoved;
            }

            activeEnemies.Clear();
        }
    }
}