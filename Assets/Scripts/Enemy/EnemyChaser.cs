using UnityEngine;

namespace DiamondMind.TopDownPrototype.Enemy
{
    public class EnemyChaser : EnemyBase
    {
        [SerializeField] private float dashDuration = 0.2f;

        public float DashDuration { get {  return dashDuration; } }
        public bool IsDashReady => Time.time >= _nextDashAllowedTime;

        private float _nextDashAllowedTime;

        protected override void Awake()
        {
            base.Awake();
        }

        public void SetChaseSpeed()
        {
            CurrentSpeed = chaseSpeed;
        }

        public void StartDashCooldown()
        {
            _nextDashAllowedTime = Time.time + DashCoolDown;
        }

    }

}
