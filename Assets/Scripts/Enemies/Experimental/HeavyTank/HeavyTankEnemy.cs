using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

namespace Game.Enemies.Experimental
{
    public class HeavyTankEnemy : ExperimentalEnemyBase
    {
        [Header("Tank References")]
        [SerializeField] private HeavyProjectile projectilePrefab;
        [SerializeField] private Transform projectileSpawnPoint;
        [SerializeField] private ParticleSystem attackTelegraphEffect;

        [Header("Optional VFX / Audio Hooks")]
        [SerializeField] private UnityEvent onTelegraphStart;
        [SerializeField] private UnityEvent onTelegraphEnd;
        [SerializeField] private UnityEvent onShotFired;

        private HeavyTankStats tankStats;
        private Vector3 lastTargetPosition;
        private Vector3 smoothedTargetVelocity;
        private bool hasTargetSample;
        private bool isRecovering;

        protected override void Awake()
        {
            tankStats = baseStats as HeavyTankStats;
            if (tankStats == null)
                Debug.LogError($"{name} requires a HeavyTankStats asset assigned to baseStats.", this);

            base.Awake();
        }

        protected override void Update()
        {
            SampleTargetVelocity();
            base.Update();
        }

        protected override bool ShouldFaceTarget() => !isRecovering;

        private void SampleTargetVelocity()
        {
            if (target == null || Time.deltaTime <= 0f)
                return;

            if (!hasTargetSample)
            {
                lastTargetPosition = target.position;
                hasTargetSample = true;
                return;
            }

            Vector3 rawVelocity = (target.position - lastTargetPosition) / Time.deltaTime;
            smoothedTargetVelocity = Vector3.Lerp(smoothedTargetVelocity, rawVelocity, 10f * Time.deltaTime);
            lastTargetPosition = target.position;
        }

        protected override void HandleMovement(float distanceToTarget)
        {
            if (target == null || tankStats == null)
                return;

            if (distanceToTarget > tankStats.preferredDistance)
            {
                MoveTo(target.position);
            }
            else if (distanceToTarget < tankStats.minimumDistance)
            {
                TryRepositionAwayFromTarget();
            }
            else
            {
                StopMoving();
            }

            if (animator != null)
                animator.SetBool("Moving", Agent != null && Agent.velocity.sqrMagnitude > 0.1f);
        }

        private void TryRepositionAwayFromTarget()
        {
            Vector3 away = transform.position - target.position;
            away.y = 0f;

            if (away.sqrMagnitude < 0.001f)
                away = -transform.forward;

            Vector3 desired = transform.position + away.normalized * tankStats.repositionDistance;

            if (NavMesh.SamplePosition(desired, out NavMeshHit hit, tankStats.repositionDistance, NavMesh.AllAreas))
            {
                MoveTo(hit.position);
            }
            else
            {
                StopMoving();
            }
        }

        protected override IEnumerator PerformAttack()
        {
            if (target == null || projectilePrefab == null || tankStats == null)
                yield break;

            if (animator != null)
                animator.SetTrigger("HeavyAttack");

            if (attackTelegraphEffect != null)
                attackTelegraphEffect.Play();

            onTelegraphStart?.Invoke();

            yield return new WaitForSeconds(tankStats.telegraphDuration);

            for (int i = 0; i < tankStats.burstCount; i++)
            {
                if (IsDead || target == null)
                    break;

                FireAtTarget();

                if (i < tankStats.burstCount - 1)
                    yield return new WaitForSeconds(tankStats.burstInterval);
            }

            if (attackTelegraphEffect != null)
                attackTelegraphEffect.Stop();

            onTelegraphEnd?.Invoke();

            isRecovering = true;
            yield return new WaitForSeconds(tankStats.recoveryDuration);
            isRecovering = false;
        }

        private void FireAtTarget()
        {
            Transform spawn = projectileSpawnPoint != null ? projectileSpawnPoint : transform;
            Vector3 aimPoint = CalculateAimPoint(spawn.position);
            Vector3 direction = (aimPoint - spawn.position).normalized;

            HeavyProjectile projectile = Instantiate(
                projectilePrefab,
                spawn.position,
                Quaternion.LookRotation(direction));

            projectile.Initialize(direction, tankStats.projectileDamage, tankStats.projectileSpeed, gameObject);
            onShotFired?.Invoke();
        }

        private Vector3 CalculateAimPoint(Vector3 origin)
        {
            Vector3 aimPoint = target.position + tankStats.targetAimOffset;

            if (!tankStats.useVelocityPrediction || tankStats.projectileSpeed <= 0.01f)
                return aimPoint;

            float distance = Vector3.Distance(origin, aimPoint);
            float travelTime = Mathf.Min(distance / tankStats.projectileSpeed, tankStats.maxLeadTime);

            Vector3 horizontalVelocity = new Vector3(smoothedTargetVelocity.x, 0f, smoothedTargetVelocity.z);
            return aimPoint + horizontalVelocity * (travelTime * tankStats.predictionWeight);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            isRecovering = false;

            if (attackTelegraphEffect != null)
                attackTelegraphEffect.Stop();
        }
    }
}