using UnityEngine;
using DiamondMind.TopDownPrototype.Managers;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.Player
{
    public class PowerUpPickUp : MonoBehaviour
    {
        public PowerUp powerUp;
        public UnityEvent onPickUp; 

        private void OnTriggerEnter(Collider other)
        {
            PlayerController _player = other.GetComponent<PlayerController>();
            if (_player != null)
            {
                _player.GetComponent<PowerUpManager>().AddPowerUp(powerUp);
                onPickUp.Invoke();
            }
        }
    }
}

