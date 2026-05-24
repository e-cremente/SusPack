using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace WeaponSystem
{
    public class Weapon : MonoBehaviour
    {
        
        #region Public Variables
        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip shootSound;
        public float ShootVolume = 1f;
        public AudioClip reloadSound;
        public float reloadVolume = 1f;
       
        #endregion
        #region Private Variables

        public delegate void UpdateAmmoEvent(int currentMagAmmo, int magSize);

        public event UpdateAmmoEvent onUpdateAmmo;

        public delegate void SecondaryMagEvent(bool secondaryMag);

        public event SecondaryMagEvent onSecondaryMagUpdated;

        public delegate void ShotDelegate(Weapon weapon);

        public event ShotDelegate Shot;

        #endregion
        #region Public Variables
        
        public float shootingCooldown = 3f;
        public float reloadTime = 3.5f;

        #endregion
        #region Private Variables
        [SerializeField]
        private Projectile projectilePrefab;

        [SerializeField, Min(1)]
        private int magSize = 5;
        private int currentMagAmmo;

        public bool secondaryMagPresent;

        private float shotTime;
        private bool canShoot = true;
        private Animator animator;

        //  Variables needed in case of arm clipping through stuff
        [NonSerialized]
        public bool forcedProjectileSpawn = false;
        [NonSerialized]
        public Vector3 forcedProjectileSpawnPosition = Vector3.zero;

        #endregion
        #region Lifecycle

        private void Awake()
        {
            animator = transform.parent.GetComponent<Animator>();
        }

        private void Start()
        {
            currentMagAmmo = magSize;
            shotTime = -shootingCooldown;
        }
        #endregion
        #region Public Methods

        /*
        private void OnGUI()
        {
            GUILayout.Box($"{currentMagAmmo}");
        }
        */

        public void Shoot()
        {

            if (!canShoot)
                return;

            // Check if there is any ammo left in the mag
            if (currentMagAmmo > 0 && Time.time - shotTime > shootingCooldown)
            {
                AudioManager.instance.PlaySoundClip3D(shootSound, this.transform, audioMixerGroup, ShootVolume);
                SpawnProjectile();
                shotTime = Time.time;
                currentMagAmmo--;
                onUpdateAmmo?.Invoke(currentMagAmmo, magSize);
                Shot?.Invoke(this);
            }
        }

        public void Reload()
        {
            // I don't have a magazine i can switch to, hence simply return
            if (!secondaryMagPresent || !canShoot) return;

            AudioManager.instance.PlaySoundClip3D(reloadSound, this.transform, audioMixerGroup, reloadVolume);
            currentMagAmmo = magSize;
            secondaryMagPresent = false;
            onSecondaryMagUpdated?.Invoke(false);
            animator.SetTrigger("Reload");
            canShoot = false;
            StartCoroutine(ShootingAllowed(reloadTime)); // Removes from the list after the clip duration
        }

        public void AddAmmo()
        {
            secondaryMagPresent = true;
            onSecondaryMagUpdated?.Invoke(true);
        }
        #endregion
        #region Private Methods

        private void OnDrawGizmos()
        {
            Gizmos.DrawSphere(transform.position, 0.15f);
        }

        private void SpawnProjectile()
        {
            // No need to check if we have enough ammo to shoot because we did it in the Shoot() function
            // Spawn the projectile
            Projectile spawnedProjectile;

            if (forcedProjectileSpawn)
            {
                spawnedProjectile = Instantiate<Projectile>(projectilePrefab, forcedProjectileSpawnPosition, transform.rotation);
            }
            else
            {
                spawnedProjectile = Instantiate<Projectile>(projectilePrefab, transform.position, transform.rotation);
            }
            
            Destroy(spawnedProjectile.gameObject, 3f);          
        }

        private IEnumerator ShootingAllowed(float delay)
        {
            yield return new WaitForSeconds(delay);
            canShoot = true;
            onUpdateAmmo?.Invoke(currentMagAmmo, magSize);
        }
        #endregion
    }
}
