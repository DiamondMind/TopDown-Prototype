using UnityEngine;
using DiamondMind.TopDownPrototype.Enemy;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class EnemyMoveState : EnemyState
    {
        public EnemyMoveState(EnemyBase _enemy, StateMachine _stateMachine)
         : base(_enemy, _stateMachine) { }

        public override void Enter()
        {
            stateName = "Move";
            _enemy.SetEnemyState(stateName);
            _enemy.SetMoveSpeed();
        }

        public override void UpdateLogic()
        {
            if (_enemy._player == null)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }

            float distance = Vector3.Distance(_enemy.transform.position, _enemy._player.position);

            // TRANSITION: Go to to idle if enemy has lost player
            if (distance >= _enemy.DisengageRange)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }

            // TRANSITION: Enter Shoot state if within fire window
            if (_enemy is EnemyShooter _enemyShooter)
            {
                if (distance >= _enemy.MinAttackDistance && distance <= _enemy.MaxAttackDistance)
                {
                    _stateMachine.ChangeState(new EnemyShooterState(_enemyShooter, _stateMachine));

                    return;
                }

            }

        }

        public override void UpdatePhysics()
        {
            float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);
            Vector3 moveDir = Vector3.zero;

            // Too close, so give space
            if (dist < _enemy.MinAttackDistance)
            {
                moveDir = (_enemy.transform.position - _enemy._player.position).normalized;
            }
            // Too far, so move closer
            else if (dist > _enemy.MaxAttackDistance)
            {
                moveDir = (_enemy._player.position - _enemy.transform.position).normalized;
            }

            if (moveDir != Vector3.zero)
            {
                _enemy._rb.linearVelocity = moveDir * _enemy.ShooterMoveSpeed;

                Quaternion look = Quaternion.LookRotation((_enemy._player.position - _enemy.transform.position).normalized, Vector3.up);
                _enemy.transform.rotation = Quaternion.Slerp(_enemy.transform.rotation, look, 15f * Time.fixedDeltaTime);
            }
            else
            {
                _enemy._rb.linearVelocity = Vector3.zero;
            }
        }

        public override void Exit()
        {

        }

    }

}
