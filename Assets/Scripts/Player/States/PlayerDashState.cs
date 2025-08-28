using DiamondMind.TopDownPrototype.Player;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class PlayerDashState : PlayerState
    {
        private float dashDuration = 0.2f;
        private float dashTimer;

        public PlayerDashState(PlayerController _player, StateMachine _stateMachine)
        : base(_player, _stateMachine) { }

        public override void Enter()
        {
            stateName = "Dash";
            _player.SetPlayerState(stateName);

            dashTimer = dashDuration;
            // Consume a dash
            _player.CurrentDashCount++;

            _player.StartDash();
        }

        public override void UpdateLogic()
        {
            dashTimer -= Time.deltaTime;

            // End dash
            if (dashTimer <= 0)
            {
                // TRANSITION: If proper conditions are met, transition to self
                if (_player.IsDashPressed && _player.CurrentDashCount < _player.MaxDashCount)
                {
                    _stateMachine.ChangeState(new PlayerDashState(_player, _stateMachine));
                }
                // TRANSITION: Return to normal move state
                else if (_player.MoveInput.sqrMagnitude > 0.1f)
                {
                    _player.ResetDashCount();
                    _stateMachine.ChangeState(new PlayerMoveState(_player, _stateMachine));
                }
                // TRANSITION: Return to idle
                else
                {
                    _player.ResetDashCount();
                    _stateMachine.ChangeState(new PlayerIdleState(_player, _stateMachine));
                }
            }
        }

        public override void UpdatePhysics()
        {
            // Dash moves in the player forward direction 
            Vector3 dashDirection = _player.transform.forward;
            _player._rb.linearVelocity = dashDirection * _player.DashSpeed;
        }


        public override void Exit()
        {
            _player.StopDash();
            // Reset velocity
            _player._rb.linearVelocity = Vector3.zero;
        }
    }

}

