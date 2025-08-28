using DiamondMind.TopDownPrototype.Enemy;
using DiamondMind.TopDownPrototype.Managers;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.StateBehaviour
{
    public class EnemyShooterState : EnemyState
    {
        private readonly EnemyShooter _shooter;

        private float nextFireTime;

        public EnemyShooterState(EnemyShooter _enemy, StateMachine _stateMachine) : base(_enemy, _stateMachine)
        {
            _shooter = _enemy;
        }

        public override void Enter()
        {
            stateName = "ShooterAttack";
            _enemy.SetEnemyState(stateName);
            _shooter.ResetSpeed();

            nextFireTime = Time.time + _shooter.FireInterval;
        }

        public override void UpdateLogic()
        {
            if (_enemy._player == null)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }

            float distance = Vector3.Distance(_enemy.transform.position, _enemy._player.position);

            // TRANSITION: Move to idle if enemy has lost player
            if (distance > _enemy.DisengageRange)
            {
                _stateMachine.ChangeState(new EnemyIdleState(_enemy, _stateMachine));
                return;
            }
            // TRANSITION: Stop shoting if not within acceptable range and follow player
            else if (distance < _enemy.MinAttackDistance || distance > _enemy.MaxAttackDistance)
            {
                _stateMachine.ChangeState(new EnemyMoveState(_shooter, _stateMachine));
                return;
            }

            // Shooting logic
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + _shooter.FireInterval;
            }

        }

        public override void UpdatePhysics()
        {
            // Face the player, no movement while shooting
            Vector3 toPlayer = (_enemy._player.position - _enemy.transform.position).normalized;
            if (toPlayer != Vector3.zero)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer, Vector3.up);
                _enemy.transform.rotation = Quaternion.Slerp(_enemy.transform.rotation, look, 20f * Time.fixedDeltaTime);
            }

            _enemy._rb.linearVelocity = Vector3.zero;
        }

        private void Shoot()
        {
            if (_shooter.ProjectilePrefab == null) 
                return;

            GameObject projectile = ObjectPoolManager.Instance.Get(StaticStrings.ProjectilePrefab);
            projectile.transform.position = _shooter.muzzle.position;
            projectile.transform.rotation = _enemy.transform.rotation;
            projectile.transform.SetParent(_enemy.transform, true);

            if (projectile.TryGetComponent<Rigidbody>(out Rigidbody projectileRb))
            {
                Vector3 dir = (_enemy._player.position - _enemy.transform.position).normalized;
                projectileRb.linearVelocity = dir * _shooter.ProjectileSpeed;
            }

            _shooter.PlayShootSfx();
        }

        public override void Exit()
        {
            
        }

    }

}

