using UnityEngine;
using DiamondMind.TopDownPrototype.Player;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public abstract class PlayerState : State
    {
        protected PlayerController _player;

        protected PlayerState(PlayerController _player, StateMachine _stateMachine) : base(_stateMachine)
        {
            this._player = _player;
        }
    }

}
