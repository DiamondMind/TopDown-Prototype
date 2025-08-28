using UnityEngine;
using DiamondMind.TopDownPrototype.StateBehaviour;
using UnityEngine.InputSystem;
using System;

namespace DiamondMind.TopDownPrototype.Player
{
    public enum CharacterState
    {
        Idle, Move, Dash,
    }
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("---------- Player Settings ----------")]
        [SerializeField] private CharacterState playerState;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float dashSpeed = 10f;
        [SerializeField] private float dashCooldown = 1f;

        public Rigidbody _rb { get; private set; }
        public StateMachine _stateMachine { get; private set; }
        private PlayerInputActions _inputActions;
        private PlayerHealth _health;

        public Vector2 MoveInput { get; private set; }
        public bool IsDashPressed { get; private set; }
        public bool IsDashing { get; private set; }
        public float MoveSpeed
        {
            get { return moveSpeed; }
            private set { moveSpeed = value; }
        }
        public float DashSpeed { get { return dashSpeed; } }
        public float DashCooldown { get { return dashCooldown; } }
        public int MaxDashCount { get; set; } = 1;
        public int CurrentDashCount { get; set; }
        public float DashCooldownTimer { get; private set; }
        public bool IsShieldActive { get; set; }

        private float startSpeed;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _stateMachine = new StateMachine();
            _health = GetComponent<PlayerHealth>();
            startSpeed = moveSpeed;
        }

        private void Start()
        {
            _stateMachine.Initialize(new PlayerIdleState(this, _stateMachine));
        }

        private void OnEnable()
        {
            _inputActions = new PlayerInputActions();

            _inputActions.Gameplay.Enable();
            _inputActions.Gameplay.Move.performed += OnMove;
            _inputActions.Gameplay.Move.canceled += OnMove;
            _inputActions.Gameplay.Dash.started += OnDash;
            _inputActions.Gameplay.Dash.canceled += OnDash;
        }

        private void OnDisable()
        {
            _inputActions.Gameplay.Disable();
        }

        private void Update()
        {
            _stateMachine._CurrentState?.UpdateLogic();
            UpdateDashCooldown();
            _health.TogggleShield(IsShieldActive);
        }

        private void FixedUpdate()
        {
            _stateMachine._CurrentState?.UpdatePhysics();
        }

        public void SetPlayerState(string newState)
        {
            if(Enum.TryParse(newState, out  CharacterState parsedState))
            {
                playerState = parsedState;
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.started) IsDashPressed = true;
            if (context.canceled) IsDashPressed = false;
        }


        public bool CanDash() => DashCooldownTimer <= 0f;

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
            DashCooldownTimer = dashCooldown;
        }

        private void UpdateDashCooldown()
        {
            if (DashCooldownTimer > 0)
                DashCooldownTimer -= Time.deltaTime;
        }

        public void ApplySpeedMultiplier(float multiplier)
        {
            MoveSpeed *= multiplier;
        }

        public void ResetMoveSpeed()
        {
            MoveSpeed = startSpeed;
        }

        public void ResetDashCount()
        {
            CurrentDashCount = 0;
        }

    }

}
