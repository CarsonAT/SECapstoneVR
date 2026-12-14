using UnityEngine;
using UnityEngine.Events;

namespace Game.Enemies.Experimental
{
    public class ExperimentalPlayerHealth : MonoBehaviour, IDamageable
    {
        [Header("Health Settings")]
        [Min(1f)] [SerializeField] private float maxHealth = 100f;
        [Min(0f)] [SerializeField] private float hitInvulnerabilityDuration = 0.25f;
        [SerializeField] private bool logDamageToConsole = true;

        [Header("Events")]
        [SerializeField] private UnityEvent<float, float> onHealthChanged;
        [SerializeField] private UnityEvent onDamaged;
        [SerializeField] private UnityEvent onDied;

        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }

        private float nextDamageAllowedTime;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            onHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f || Time.time < nextDamageAllowedTime)
                return;

            nextDamageAllowedTime = Time.time + hitInvulnerabilityDuration;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

            if (logDamageToConsole)
                Debug.Log($"[ExperimentalPlayerHealth] Took {amount} damage. Remaining HP: {CurrentHealth}/{maxHealth}", this);

            onDamaged?.Invoke();
            onHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f)
            {
                IsDead = true;
                if (logDamageToConsole)
                    Debug.Log("[ExperimentalPlayerHealth] Player defeated.", this);

                onDied?.Invoke();
            }
        }

        public void ResetHealth()
        {
            IsDead = false;
            CurrentHealth = maxHealth;
            onHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}