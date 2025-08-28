using UnityEngine;
using DiamondMind.TopDownPrototype.Enemy;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public abstract class EnemyState : State
    {
        protected EnemyBase _enemy;

        protected EnemyState(EnemyBase enemy, StateMachine stateMachine) : base(stateMachine)
        {
            this._enemy = enemy;
        }
    }

}
