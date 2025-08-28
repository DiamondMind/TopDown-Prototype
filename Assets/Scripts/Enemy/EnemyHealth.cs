using DiamondMind.TopDownPrototype.Managers;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.Enemy
{
    public class EnemyHealth : Health
    {

        protected override void Die()
        {
            if(debugMode) Debug.Log($"{gameObject.name} died");

            if (this.TryGetComponent<EnemyChaser>(out _))
            {
                GameManager.Instance.AddScore(10);
            }
            else if (this.TryGetComponent<EnemyShooter>(out _))
            {
                GameManager.Instance.AddScore(15);
            }
        }
    }
}

