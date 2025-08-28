using UnityEngine;

namespace DiamondMind.TopDownPrototype.Player
{
    [CreateAssetMenu(menuName = "PowerUps/DoubleDash")]
    public class DoubleDash : PowerUp
    {
        public override void Apply(PlayerController _player)
        {
            _player.MaxDashCount = 2;
        }

        public override void Remove(PlayerController _player)
        {
            _player.MaxDashCount = 1;
        }

    }
}

