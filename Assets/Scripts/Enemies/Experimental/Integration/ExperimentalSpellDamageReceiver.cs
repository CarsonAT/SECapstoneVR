using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies.Experimental
{
    [RequireComponent(typeof(ExperimentalEnemyBase))]
    public class ExperimentalSpellDamageReceiver : MonoBehaviour
    {
        [Tooltip("Damage dealt each time an existing ProjectileCollision spell orb hits this enemy.")]
        [Min(1f)]
        [SerializeField] private float defaultSpellDamage = 35f;

        private ExperimentalEnemyBase enemy;
        private readonly HashSet<ProjectileCollision> processedProjectiles =
            new HashSet<ProjectileCollision>();

        private void Awake()
        {
            enemy = GetComponent<ExperimentalEnemyBase>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (enemy == null || enemy.IsDead)
                return;

            ProjectileCollision spellOrb = collision.collider.GetComponentInParent<ProjectileCollision>();
            if (spellOrb == null)
                return;

            processedProjectiles.RemoveWhere(p => p == null);

            if (!processedProjectiles.Add(spellOrb))
                return;

            enemy.TakeDamage(defaultSpellDamage);
        }

        private void OnDisable()
        {
            processedProjectiles.Clear();
        }
    }
}