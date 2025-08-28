using UnityEngine;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.Enemy
{
    public class EnemyProjectile : MonoBehaviour
    {
        public bool debugMode;
        [SerializeField] private int defaultDamage = 10;
        [SerializeField] private float hitReactionForce = 5f;
        [SerializeField] private UnityEvent onHit;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject == this.gameObject)
                return;

            Transform otherGO = collision.transform;
            // Deal damage to the generic health class of Player or Enemy
            if (otherGO.TryGetComponent<Health>(out Health _targetHealth))
            {
                _targetHealth.TakeDamage(defaultDamage);
                // Trigger hit reaction
                ApplyKnockback(otherGO, this.transform);
                if (debugMode) Debug.Log($"Enemy hit {otherGO.tag}");
            }

            /// Object is returned to pool externally using the <see cref="onHit"/> event
            onHit.Invoke();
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

