using DiamondMind.TopDownPrototype.Player;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(PlayerController _player, StateMachine _stateMachine)
        : base(_player, _stateMachine) { }

        public override void Enter()
        {
            stateName = "Idle";
            _player.SetPlayerState(stateName);
            // Reset velocity to ensure stop
            _player._rb.linearVelocity = Vector3.zero;
        }

        public override void UpdateLogic()
        {
            // If move input is pressed, switch to move state
            if (_player.MoveInput.sqrMagnitude > 0.1f)
            {
                _stateMachine.ChangeState(new PlayerMoveState(_player, _stateMachine));
            }

            // If dash input is pressed
            if (_player.IsDashPressed && _player.CanDash())
            {
                _stateMachine.ChangeState(new PlayerDashState(_player, _stateMachine));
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
