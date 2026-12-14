using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Enemies.Experimental
{
    [RequireComponent(typeof(NavMeshAgent))]
    public abstract class ExperimentalEnemyBase : MonoBehaviour, IDamageable
    {
        [Header("Core References")]
        [SerializeField] protected ExperimentalEnemyStats baseStats;
        [SerializeField] protected Transform target;
        [SerializeField] protected Animator animator;

        [Header("Targeting")]
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool searchForPlayerOnStart = true;
        [Tooltip("Falls back to Camera.main if no GameObject has the Player tag (useful for XR Origin rigs).")]
        [SerializeField] private bool fallbackToMainCamera = true;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float deathDestroyDelay = 2f;

        protected NavMeshAgent Agent { get; private set; }
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsAttacking { get; private set; }

        public event Action<ExperimentalEnemyBase> Died;
        public event Action<ExperimentalEnemyBase> Removed;

        private float nextDecisionTime;
        private float nextAttackTime;
        private Vector3 lastDestination;
        private bool hasDestination;
        private bool hasNotifiedRemoved;

        protected virtual void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            ApplyStats();
        }

        protected virtual void Start()
        {
            if (target == null && searchForPlayerOnStart)
                ResolveDefaultTarget();

            float interval = baseStats != null ? baseStats.decisionInterval : 0.25f;
            nextDecisionTime = Time.time + UnityEngine.Random.Range(0f, interval);
        }

        private void ResolveDefaultTarget()
        {
            if (!string.IsNullOrEmpty(playerTag))
            {
                GameObject player = GameObject.FindGameObjectWithTag(playerTag);
                if (player != null)
                {
                    target = player.transform;
                    return;
                }
            }

            if (fallbackToMainCamera && Camera.main != null)
                target = Camera.main.transform;
        }

        protected virtual void ApplyStats()
        {
            if (baseStats == null)
            {
                Debug.LogError($"{name} is missing an ExperimentalEnemyStats asset.", this);
                CurrentHealth = 1f;
                return;
            }

            CurrentHealth = baseStats.maxHealth;
            Agent.speed = baseStats.movementSpeed;
            Agent.stoppingDistance = baseStats.stoppingDistance;
        }

        protected virtual void Update()
        {
            if (IsDead || target == null || baseStats == null)
                return;

            if (ShouldFaceTarget())
                FaceTarget();

            if (Time.time < nextDecisionTime)
                return;

            nextDecisionTime = Time.time + baseStats.decisionInterval;

            float distance = Vector3.Distance(transform.position, target.position);

            if (!IsAttacking && distance <= baseStats.attackRange && Time.time >= nextAttackTime)
            {
                StartCoroutine(AttackRoutine());
            }
            else if (!IsAttacking)
            {
                HandleMovement(distance);
            }
        }

        protected virtual bool ShouldFaceTarget() => true;

        private void FaceTarget()
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                return;

            Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, desiredRotation, turnSpeed * Time.deltaTime);
        }

        private IEnumerator AttackRoutine()
        {
            if (IsDead || IsAttacking)
                yield break;

            IsAttacking = true;
            StopMoving();

            yield return PerformAttack();

            IsAttacking = false;

            if (baseStats != null)
                nextAttackTime = Time.time + baseStats.attackCooldown;
        }

        protected abstract void HandleMovement(float distanceToTarget);
        protected abstract IEnumerator PerformAttack();

        public virtual void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            CurrentHealth -= amount;

            if (animator != null)
                animator.SetTrigger("Hit");

            if (CurrentHealth <= 0f)
                Die();
        }

        protected virtual void Die()
        {
            if (IsDead)
                return;

            IsDead = true;
            StopAllCoroutines();
            IsAttacking = false;

            if (Agent != null && Agent.isOnNavMesh)
            {
                Agent.isStopped = true;
                Agent.ResetPath();
            }

            Died?.Invoke(this);
            NotifyRemovedOnce();

            if (animator != null)
                animator.SetTrigger("Die");

            Destroy(gameObject, deathDestroyDelay);
        }

        protected void MoveTo(Vector3 destination)
        {
            if (Agent == null || !Agent.isOnNavMesh || IsDead || IsAttacking)
                return;

            float threshold = baseStats != null ? baseStats.repathDistanceThreshold : 0.75f;
            bool destinationChanged = !hasDestination ||
                (destination - lastDestination).sqrMagnitude >= threshold * threshold;

            if (destinationChanged || !Agent.hasPath)
            {
                Agent.isStopped = false;
                Agent.SetDestination(destination);
                lastDestination = destination;
                hasDestination = true;
            }
        }

        protected void StopMoving()
        {
            if (Agent != null && Agent.isOnNavMesh)
                Agent.isStopped = true;

            hasDestination = false;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void NotifyRemovedOnce()
        {
            if (hasNotifiedRemoved)
                return;

            hasNotifiedRemoved = true;
            Removed?.Invoke(this);
        }

        protected virtual void OnDisable()
        {
            StopAllCoroutines();
            IsAttacking = false;
        }

        protected virtual void OnDestroy()
        {
            NotifyRemovedOnce();
        }
    }
}