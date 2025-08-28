using UnityEngine;

namespace DiamondMind.TopDownPrototype.Player
{
    [CreateAssetMenu(menuName = "PowerUps/Shield")]
    public class Shield : PowerUp
    {
        public override void Apply(PlayerController _player)
        {
            _player.IsShieldActive = true;
        }

        public override void Remove(PlayerController _player)
        {
            _player.IsShieldActive = false;
        }
    }

}
