using DiamondMind.TopDownPrototype.Managers;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.Player
{
    public class PlayerHealth : Health
    {
        
        protected override void Die()
        {
            if (debugMode) Debug.Log("Player died!");
            GameManager.Instance.StopGame();
        }
    }

}
