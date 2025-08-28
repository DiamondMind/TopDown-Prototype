using DiamondMind.TopDownPrototype.Enemy;
using UnityEngine;
using UnityEngine.Events;

namespace DiamondMind.TopDownPrototype.Enemy
{
    public class EnemyShooter : EnemyBase
    {
        [Header("---------- Shooting Parameters ----------")]
        public Transform muzzle;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip shootSfx;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float fireInterval = 1.5f;
        [SerializeField] private float projectileSpeed = 10f;

        public GameObject ProjectilePrefab { get { return projectilePrefab; } }
        public float FireInterval { get { return fireInterval; } }
        public float ProjectileSpeed { get { return projectileSpeed; } }

        public void PlayShootSfx()
        {
            if(audioSource != null && shootSfx != null)
            {
                audioSource.PlayOneShot(shootSfx);
            }
        }
    }

}
