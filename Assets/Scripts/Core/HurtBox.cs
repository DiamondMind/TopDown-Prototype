using DiamondMind.TopDownPrototype.Player;
using UnityEngine;

namespace DiamondMind.TopDownPrototype
{
    public class HurtBox : MonoBehaviour
    {
        public bool debugMode;
        [SerializeField] private int defaultDamage = 10;
        [SerializeField] private float hitReactionForce = 5f;

        Health _health;

        private void Start()
        {
            _health = GetComponent<Health>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject == this.gameObject)
                return;

            Transform otherGO = collision.transform;
            // Deal damage to the generic health class of Player or Enemy
            if (otherGO.CompareTag(StaticStrings.PlayerTag) || otherGO.CompareTag(StaticStrings.EnemyTag))
            {
                _health.TakeDamage(defaultDamage);
                // Trigger hit reaction
                ApplyKnockback(this.transform, otherGO);

            }
        }

        /// <summary>
        /// Simulate hit reaction by pushing the rigidboy back a little
        /// </summary>
        /// <param name="target">The reciever</param>
        /// <param name="hitSource">The sender</param>
        private void ApplyKnockback(Transform target, Transform hitSource)
        {
            if (target.TryGetComponent<Rigidbody>(out Rigidbody _rb))
            {
                Vector3 knockDirection = (target.position - hitSource.position).normalized;
                _rb.AddForce(knockDirection * hitReactionForce, ForceMode.Impulse);
            }
        }
    }
}

