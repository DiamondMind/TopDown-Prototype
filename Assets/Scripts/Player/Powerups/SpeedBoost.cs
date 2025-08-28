using UnityEngine;

namespace DiamondMind.TopDownPrototype.Player
{
    [CreateAssetMenu(menuName = "PowerUps/SpeedBoost")]
    public class SpeedBoost : PowerUp
    {
        [Range(0.1f, 5f)]public float speedMultiplier = 1.5f;

        public override void Apply(PlayerController _player)
        {
            _player.ApplySpeedMultiplier(speedMultiplier);
        }

        public override void Remove(PlayerController _player)
        {
            _player.ResetMoveSpeed();
        }
    }
}

