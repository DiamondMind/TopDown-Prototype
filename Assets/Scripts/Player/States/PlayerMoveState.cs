using DiamondMind.TopDownPrototype.Player;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class PlayerMoveState : PlayerState
    {
        public PlayerMoveState(PlayerController _player, StateMachine _stateMachine)
        : base(_player, _stateMachine) { }

        public override void Enter() 
        {
            stateName = "Move";
            _player.SetPlayerState(stateName);
        }

        public override void UpdateLogic()
        {
            // If no input, go back to Idle
            if (_player.MoveInput.sqrMagnitude < 0.1f)
            {
                _stateMachine.ChangeState(new PlayerIdleState(_player, _stateMachine));
            }

            // If dash is pressed
            if (_player.IsDashPressed && _player.CanDash())
            {
                _stateMachine.ChangeState(new PlayerDashState(_player, _stateMachine));
            }
        }

        public override void UpdatePhysics()
        {
            // Convert input into local space movement
            Vector3 moveVector = (_player.transform.forward * _player.MoveInput.y +
                                  _player.transform.right * _player.MoveInput.x) * _player.MoveSpeed;

            _player._rb.linearVelocity = new Vector3(moveVector.x, _player._rb.linearVelocity.y, moveVector.z);
        }


        public override void Exit() 
        { 
            
        }
    }
}

