using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using DiamondMind.TopDownPrototype.Player;

namespace DiamondMind.TopDownPrototype
{
    public abstract class Health : MonoBehaviour
    {
        public bool debugMode;
        [SerializeField] private bool shieldActive;
        [SerializeField] protected int maxHealth = 100;
        [SerializeField] private float invulnerabilityTime = 1f;

        [Header("---------- Events ----------")]
        [SerializeField] private UnityEvent onTakeDamage;
        [SerializeField] private UnityEvent onDeath;

        private bool isInvulnerable;
        protected int currentHealth;

        public int CurrentHealth { get { return currentHealth; } }
        public int MaxHealth { get { return maxHealth; } }

        protected virtual void Awake()
        {
            currentHealth = maxHealth;
        }

        protected abstract void Die();

        public virtual void TakeDamage(int amount)
        {
            if (shieldActive)
                return;

            if(!isInvulnerable)
            {
                currentHealth -= amount;
                currentHealth = Mathf.Max(currentHealth, 0);

                if (debugMode) Debug.Log($"{this.gameObject.tag} took {amount} damage. Remaining HP: {currentHealth}");
                StartCoroutine(TempInvulnerability());
                onTakeDamage.Invoke();
            }
            

            if (currentHealth <= 0)
            {
                onDeath.Invoke();
                Die();
            }
        }

        public virtual void Heal(int amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }

        /// <summary>
        /// A temporary protection period after the character takes damage. 
        /// Prevents plenty hits in a one frame or a tiny window.
        /// This is done so character's entire health bar doesn't drain unrealistically
        /// </summary>
        /// <returns></returns>
        private IEnumerator TempInvulnerability()
        {
            isInvulnerable = true;
            yield return new WaitForSeconds(invulnerabilityTime);

            isInvulnerable = false;
        }

        public void TogggleShield(bool isOn)
        { 
            shieldActive = isOn;
        }

    }

}
