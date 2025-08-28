using UnityEngine;
using System.Collections.Generic;
using DiamondMind.TopDownPrototype.Player;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class PowerUpManager : MonoBehaviour
    {
        private List<ActivePowerUp> activePowerUps = new List<ActivePowerUp>();
        private PlayerController _player;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
        }

        private void Update()
        {
            // Count down timers for active powerups
            for (int i = activePowerUps.Count - 1; i >= 0; i--)
            {
                activePowerUps[i].remainingTime -= Time.deltaTime;

                if (activePowerUps[i].remainingTime <= 0)
                {
                    // When expired then remove effect and clean up
                    activePowerUps[i].powerUp.Remove(_player);
                    activePowerUps.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Adds a new powerup according to the rules below.
        /// Stackable + ExtendDuration = extends duration.
        /// Stackable + !ExtendDuration = reset duration.
        /// Not stackable = ignored if already active.
        /// </summary>
        public void AddPowerUp(PowerUp newPowerUp)
        {
            // Check if same type of powerup is already active
            ActivePowerUp existing = activePowerUps.Find(p => p.powerUp.powerUpName == newPowerUp.powerUpName);

            if (existing != null)
            {
                if (newPowerUp.canStack)
                {
                    if (newPowerUp.extendDuration)
                    {
                        // Extend current duration
                        existing.remainingTime += newPowerUp.duration;
                    }
                    else
                    {
                        // Reset timer back to full duration
                        existing.remainingTime = newPowerUp.duration;
                    }
                }
                else
                {
                    // Not stackable so ignore this pickup
                    return;
                }
            }
            else
            {
                // First time picking up this powerup
                newPowerUp.Apply(_player);
                activePowerUps.Add(new ActivePowerUp(newPowerUp, newPowerUp.duration));
            }
        }

        /// <summary>
        /// Stores info about an active powerup and its timer
        /// </summary>
        private class ActivePowerUp
        {
            public PowerUp powerUp;
            public float remainingTime;

            public ActivePowerUp(PowerUp p, float t)
            {
                powerUp = p;
                remainingTime = t;
            }
        }
    }

}
