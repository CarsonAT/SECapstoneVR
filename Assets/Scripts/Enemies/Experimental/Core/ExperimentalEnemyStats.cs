using UnityEngine;

namespace Game.Enemies.Experimental
{
    public abstract class ExperimentalEnemyStats : ScriptableObject
    {
        [Header("Health & Movement")]
        [Min(1f)] public float maxHealth = 100f;
        [Min(0f)] public float movementSpeed = 3.5f;
        [Min(0f)] public float stoppingDistance = 1.2f;

        [Header("Combat")]
        [Min(0.1f)] public float attackRange = 12f;
        [Min(0.05f)] public float attackCooldown = 2f;

        [Header("AI Scheduling & Navigation")]
        [Tooltip("Seconds between AI decisions. ~0.33s (3 Hz) is a good baseline for heavy enemies.")]
        [Min(0.02f)] public float decisionInterval = 0.33f;

        [Tooltip("Minimum distance the destination must move before recalculating a NavMesh path.")]
        [Min(0.1f)] public float repathDistanceThreshold = 0.75f;
    }
}