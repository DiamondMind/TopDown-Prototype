using UnityEngine;
using DiamondMind.TopDownPrototype.Enemy;
using DiamondMind.TopDownPrototype.Player;

namespace DiamondMind.TopDownPrototype
{
    public class HitBox : MonoBehaviour
    {
        public bool debugMode;
        [SerializeField] private int defaultDamage = 10;
        [SerializeField] private float hitReactionForce = 5f;

        private PlayerController _player;
        private EnemyBase _enemy;

        private void Start()
        {
            if (this.CompareTag(StaticStrings.PlayerTag))
                _player = this.GetComponentInParent<PlayerController>();

            if(this.CompareTag(StaticStrings.EnemyTag))
                _enemy = this.GetComponentInParent<EnemyBase>();
        }

        private void OnTriggerEnter(Collider other)
        {
            Transform otherParent = other.transform.parent;
            if (otherParent == null || otherParent.gameObject == this.gameObject)
            {
                if (other.TryGetComponent<Health>(out Health _otherHealth))
                {
                    /// Only deal damage if <seealso cref="EnemyBase.IsDashing"/>
                    if (_enemy != null && _enemy.IsDashing)
                    {
                        _otherHealth.TakeDamage(defaultDamage);
                        // Trigger hit reaction
                        ApplyKnockback(other.transform, this.transform);
                        if (debugMode) Debug.Log($"Damage done to {other.tag}");
                    }
                }

                return;
            }

            if (otherParent.TryGetComponent<Health>(out Health _targetHealth))
            {
                if(this.CompareTag(StaticStrings.PlayerTag) && other.CompareTag(StaticStrings.EnemyTag))
                {
                    /// Only deal damage if <seealso cref="PlayerController.IsDashing"/>
                    if (_player != null && _player.IsDashing)
                    {
                        _targetHealth.TakeDamage(defaultDamage);
                        // Trigger hit reaction
                        ApplyKnockback(otherParent, this.transform);

                        if (debugMode) Debug.Log("Damage done to Enemy");
                    }
                }
                else if(this.CompareTag(StaticStrings.EnemyTag))
                {
                    /// Only deal damage if <seealso cref="EnemyBase.IsDashing"/>
                    if (_enemy != null && _enemy.IsDashing)
                    {
                        _targetHealth.TakeDamage(defaultDamage);
                        // Trigger hit reaction
                        ApplyKnockback(otherParent, transform);
                        if (debugMode) Debug.Log($"Damage done to {other.tag}");
                    }
                        
                }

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
