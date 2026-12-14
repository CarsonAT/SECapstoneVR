using UnityEngine;

namespace Game.Enemies.Experimental
{
    [CreateAssetMenu(
        fileName = "HeavyTankStats",
        menuName = "Game/Enemies/Experimental/Heavy Tank Stats")]
    public class HeavyTankStats : ExperimentalEnemyStats
    {
        [Header("Tank Positioning")]
        [Min(2f)] public float preferredDistance = 16f;
        [Min(1f)] public float minimumDistance = 9f;
        [Min(1f)] public float repositionDistance = 7f;

        [Header("Heavy Ranged Attack")]
        [Min(1f)] public float projectileDamage = 28f;
        [Min(1f)] public float projectileSpeed = 14f;
        [Min(0.1f)] public float telegraphDuration = 1.4f;
        [Min(1)] public int burstCount = 2;
        [Min(0.05f)] public float burstInterval = 0.45f;
        [Min(0.1f)] public float recoveryDuration = 1.2f;

        [Header("VR Aiming & Velocity Prediction")]
        [Tooltip("Offset applied to target position (e.g., -0.25 Y aims at chest height when targeting Main Camera).")]
        public Vector3 targetAimOffset = new Vector3(0f, -0.25f, 0f);
        public bool useVelocityPrediction = true;
        [Range(0f, 1f)] public float predictionWeight = 0.65f;
        [Min(0f)] public float maxLeadTime = 1.25f;

        private void OnValidate()
        {
            if (minimumDistance >= preferredDistance)
                minimumDistance = Mathf.Max(1f, preferredDistance - 2f);

            if (attackRange < preferredDistance)
                attackRange = preferredDistance + 1f;
        }
    }
}