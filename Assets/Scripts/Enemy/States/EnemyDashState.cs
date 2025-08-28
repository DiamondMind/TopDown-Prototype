using DiamondMind.TopDownPrototype.Enemy;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class EnemyDashState : EnemyState
    {
        private readonly EnemyChaser _chaser;
        private enum Phase { DashIn, Retreat }
        private Phase phase;
        private float phaseTimer;

        public EnemyDashState(EnemyChaser _enemy, StateMachine _stateMachine)
            : base(_enemy, _stateMachine)
        {
            _chaser = _enemy;
        }

        public override void Enter()
        {
            stateName = "DashAttack";
            _enemy.SetEnemyState(stateName);

            phase = Phase.DashIn;
            phaseTimer = _chaser.DashDuration;
            _enemy.StartDash();
        }

        public override void UpdateLogic()
        {
            if (_enemy._player == null)
            {
                EndDashAndCooldown();
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));

                return;
            }

            phaseTimer -= Time.deltaTime;

            // End of phase handling
            if (phaseTimer <= 0f)
            {
                float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);

                if (phase == Phase.DashIn)
                {
                    // Switch to retreat phase
                    phase = Phase.Retreat;
                    phaseTimer = _chaser.DashDuration * 2f;

                }
                // Retreat ended
                else
                {
                    EndDashAndCooldown();

                    // TRANSITION: Dash complete so move to another state
                    if (dist > _chaser.DisengageRange)
                    {
                        _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                    }
                    else
                    {
                        _stateMachine.ChangeState(new EnemyChaseState(_chaser, _stateMachine));
                    }
                }
            }
            else if (phase == Phase.Retreat)
            {

                float dist = Vector3.Distance(_enemy.transform.position, _enemy._player.position);
                if (dist >= _chaser.MaxAttackDistance)
                {
                    EndDashAndCooldown();
                    _stateMachine.ChangeState(new EnemyChaseState(_chaser, _stateMachine));
                }
            }
        }

        public override void UpdatePhysics()
        {
            if (_enemy._player == null) return;

            // Always face the player
            Vector3 toPlayer = (_enemy._player.position - _enemy.transform.position).normalized;
            if (toPlayer != Vector3.zero)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer, Vector3.up);
                _enemy.transform.rotation = Quaternion.Slerp(_enemy.transform.rotation, look, 20f * Time.fixedDeltaTime);
            }

            // Apply dash or retreat velocity per phase
            if (phase == Phase.DashIn)
            {
                _enemy._rb.linearVelocity = toPlayer * _chaser.DashSpeed;
            }
            // Retreat
            else
            {
                Vector3 away = (- toPlayer);
                _enemy._rb.linearVelocity = away * _chaser.ChaseSpeed;
            }
        }

        private void EndDashAndCooldown()
        {
            _enemy.StopDash();
            _enemy._rb.linearVelocity = Vector3.zero;
            _chaser.StartDashCooldown(); 
        }

        public override void Exit()
        {
            _enemy.StopDash();
            _enemy._rb.linearVelocity = Vector3.zero;
        }
    }

}
