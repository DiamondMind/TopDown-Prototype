using UnityEngine;
using DiamondMind.TopDownPrototype.StateBehaviour;
using DiamondMind.TopDownPrototype.Player;
using System;

namespace DiamondMind.TopDownPrototype.Enemy
{
    public enum EnemyState
    {
        Idle, Chase, Move, ShooterAttack, DashAttack
    }

    [RequireComponent(typeof(Rigidbody))]
    public class EnemyBase : MonoBehaviour
    {
        public bool debugMode;
        [Header("---------- General Settings ----------")]
        [SerializeField] private EnemyState enemyState;
        [Tooltip("Chaser pursues player at this speed")]
        [SerializeField] protected float chaseSpeed = 4f;
        [Tooltip("Shooter keeps distance at this slower speed")]
        [SerializeField] protected float shooterMoveSpeed = 2f;
        [Tooltip("Shooter keeps distance at this slower speed")]
        [SerializeField] protected float detectionRange = 10f;
        [Tooltip("Threshold distance to return to idle if player is too far away")]
        [SerializeField] private float disengageRange = 15f;

        [Header("---------- Distances Parameters ----------")]
        [Tooltip("Minimum distance to engage the player")]
        [SerializeField] private float minAttackDistance = 5f;
        [Tooltip("Maximum distance to engage the player")]
        [SerializeField] private float maxAttackDistance = 8f;

        [Header("---------- Dash Settings ----------")]
        [SerializeField] private float dashSpeed = 10f;
        [SerializeField] private float dashCooldown = 1f;

        public Transform _player { get; private set; }
        public Rigidbody _rb { get; private set; }
        public StateMachine _stateMachine { get; private set; }

        public float CurrentSpeed { get; set;}
        public float ChaseSpeed { get { return chaseSpeed; } }
        public float ShooterMoveSpeed { get { return shooterMoveSpeed; } }
        public float DetectionRange { get { return detectionRange; } }
        public float DisengageRange { get { return disengageRange; } }
        public bool IsDashing { get; private set; }
        public float DashSpeed { get { return dashSpeed; } }
        public float MinAttackDistance { get { return minAttackDistance; } }
        public float MaxAttackDistance { get { return maxAttackDistance; } }
        public float DashCoolDown { get { return dashCooldown; } }

        private float dashCooldownTimer;

        protected virtual void Awake()
        {
            _player = GameObject.FindGameObjectWithTag(StaticStrings.PlayerTag).transform;

            _rb = GetComponent<Rigidbody>();
            _stateMachine = new StateMachine();
        }

        protected virtual void Start()
        {
            _stateMachine.Initialize(new EnemyIdleState(this, _stateMachine));
        }

        protected virtual void Update()
        {
            _stateMachine._CurrentState?.UpdateLogic();
            UpdateDashCooldown();
        }

        protected virtual void FixedUpdate()
        {
            _stateMachine._CurrentState?.UpdatePhysics();
        }

        public void SetEnemyState(string newState)
        {
            if (Enum.TryParse(newState, out EnemyState parsedState))
            {
                enemyState = parsedState;
            }
        }

        public void ResetSpeed()
        {
            CurrentSpeed = 0f;
        }

        public void SetMoveSpeed()
        {
            CurrentSpeed = shooterMoveSpeed;
        }

        public bool CanDash() => dashCooldownTimer <= 0f;

        public void StartDash()
        {
            IsDashing = true;
            StartDashCooldown();
        }

        public void StopDash()
        {
            IsDashing = false;
        }

        private void StartDashCooldown()
        {
            dashCooldownTimer = dashCooldown;
        }

        private void UpdateDashCooldown()
        {
            if (dashCooldownTimer > 0)
                dashCooldownTimer -= Time.deltaTime;
        }
    }

}

