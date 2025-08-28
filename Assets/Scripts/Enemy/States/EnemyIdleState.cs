using DiamondMind.TopDownPrototype.Enemy;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class EnemyIdleState : EnemyState
    {
        public EnemyIdleState(EnemyBase _enemy, StateMachine _stateMachine)
         : base(_enemy, _stateMachine) { }

        public override void Enter()
        {
            stateName = "Idle";
            _enemy.SetEnemyState(stateName);
            _enemy.ResetSpeed();

            _enemy._rb.linearVelocity = Vector3.zero;
        }

        public override void UpdateLogic()
        {
            if (_enemy._player == null) return;

            float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);
            
            // TRANSITION: Activate enemy if player is within detection range
            if (dist <= _enemy.DetectionRange)
            {
                // Chaser enemy
                if (_enemy is EnemyChaser chaser)
                {
                    _stateMachine.ChangeState(new EnemyChaseState(chaser, _stateMachine));
                }
                // Shooter enemy
                else if (_enemy is EnemyShooter shooter)
                {
                    _stateMachine.ChangeState(new EnemyMoveState(shooter, _stateMachine));
                }

            }
        }


        public override void UpdatePhysics() 
        {

        }

        public override void Exit() 
        {

        }
    }

}
