using UnityEngine;
using DiamondMind.TopDownPrototype.Enemy;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class EnemyChaseState : EnemyState
    {
        private readonly EnemyChaser _chaser;

        public EnemyChaseState(EnemyChaser _enemy, StateMachine _stateMachine) : base(_enemy, _stateMachine)
        {
            _chaser = _enemy;
        }

        public override void Enter()
        {
            stateName = "Chase";
            _enemy.SetEnemyState(stateName);
            _chaser.SetChaseSpeed();
        }

        public override void UpdateLogic()
        {
            if (_enemy._player == null)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }

            float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);

            // TRANSITION: Move to idle if enemy has lost player
            if (dist > _chaser.DisengageRange)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }

            // TRANSITION: Move to dash(attack) state if within dash range and cooldwn is ready
            if (dist <= _chaser.MinAttackDistance && _chaser.IsDashReady)
            {
                _stateMachine.ChangeState(new EnemyDashState(_chaser, _stateMachine));
                return;
            }
        }

        public override void UpdatePhysics()
        {
            if (_enemy._player == null) return;

            Vector3 toPlayer = (_enemy._player.position - _enemy.transform.position).normalized;
            float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);

            if (dist > _chaser.MinAttackDistance)
            {
                // Chase the player
                _enemy._rb.linearVelocity = toPlayer * _enemy.ChaseSpeed;
            }
            else
            {
                // Stop movement
                _enemy._rb.linearVelocity = Vector3.zero;
            }

            if (toPlayer != Vector3.zero)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer, Vector3.up);
                _enemy.transform.rotation = Quaternion.Slerp(_enemy.transform.rotation, look, 15f * Time.fixedDeltaTime);
            }
        }


        public override void Exit()
        {
            _enemy._rb.linearVelocity = Vector3.zero;
        }
    }

}
