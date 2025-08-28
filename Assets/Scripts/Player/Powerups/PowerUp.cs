using UnityEngine;

namespace DiamondMind.TopDownPrototype.Player
{
    public abstract class PowerUp : ScriptableObject
    {
        public string powerUpName;
        public float duration = 5f; 
        public bool canStack;
        public bool extendDuration;
        public abstract void Apply(PlayerController _player);
        public abstract void Remove(PlayerController _player);
    }

}
