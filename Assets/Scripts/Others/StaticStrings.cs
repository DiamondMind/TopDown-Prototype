using UnityEngine;

namespace DiamondMind.TopDownPrototype
{
    /// <summary>
    /// Storing all strings in a central location. This will allow easily modification and help avoid string matching errors
    /// </summary>
    public static class StaticStrings 
    {
        public static string EnemyChaserPrefab = "Enemy Chaser";
        public static string EnemyShooterPrefab = "Enemy Shooter";
        public static string ProjectilePrefab = "Projectile";

        public static string ShieldPrefab = "Shield PowerUp";
        public static string SpeedBoostPrefab = "SpeedBoost PowerUp";
        public static string DoubleDashPrefab = "DoubleDash PowerUp";

        public static string PlayerTag = "Player";
        public static string EnemyTag = "Enemy";

        public static string LookInputAction = "Look";
        public static string ScrollWheelInputAction = "ScrollWheel";
    }
}

