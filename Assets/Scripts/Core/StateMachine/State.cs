using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public abstract class State 
    {
        protected string stateName = "";
        protected StateMachine _stateMachine;

        protected State(StateMachine stateMachine)
        {
            this._stateMachine = stateMachine;
        }

        public abstract void Enter();
        public abstract void UpdateLogic();
        public abstract void UpdatePhysics();
        public abstract void Exit();

    }

}
