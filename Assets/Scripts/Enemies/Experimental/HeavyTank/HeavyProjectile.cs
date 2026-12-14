using UnityEngine;

namespace Game.Enemies.Experimental
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public class HeavyProjectile : MonoBehaviour
    {
        [Header("Projectile Settings")]
        [SerializeField] private float lifetime = 6f;
        [SerializeField] private GameObject impactEffectPrefab;

        private Rigidbody rb;
        private float damage;
        private GameObject owner;
        private bool initialized;
        private bool hasHit;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        public void Initialize(
            Vector3 direction,
            float damageAmount,
            float speed,
            GameObject projectileOwner)
        {
            Vector3 normalizedDir = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
            damage = Mathf.Max(0f, damageAmount);
            owner = projectileOwner;
            initialized = true;

            transform.rotation = Quaternion.LookRotation(normalizedDir);
            rb.linearVelocity = normalizedDir * speed;

            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!initialized || hasHit)
                return;

            if (owner != null && (other.gameObject == owner || other.transform.IsChildOf(owner.transform)))
                return;

            if (IsIgnoredTag(other.tag))
                return;

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                hasHit = true;
                damageable.TakeDamage(damage);
                SpawnImpactAndDestroy();
                return;
            }

            if (!other.isTrigger)
            {
                hasHit = true;
                SpawnImpactAndDestroy();
            }
        }

        private static bool IsIgnoredTag(string tagName)
        {
            return tagName == "Hand" || tagName == "hand" || tagName == "Socket";
        }

        private void SpawnImpactAndDestroy()
        {
            if (impactEffectPrefab != null)
                Instantiate(impactEffectPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}