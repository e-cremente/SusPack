using UnityEngine;
using UnityEngine.AI;
using PlayerAssembly;
using SharedInLevels;
using System;
using UnityEngine.Audio;

namespace AI
{
    [RequireComponent(typeof(EnemyHearing))]
    [RequireComponent(typeof(EnemyVision))]
    public class EnemyAI : MonoBehaviour
    {
        public EnemyVision vision;
        public EnemyHearing hearing;
        [NonSerialized]
        public Player player;

        public float hearingWalk = 2;
        public float hearingRun = 3;
        public float hearingCrouch = 1;

        private EnemyPatrol patrol;
        [HideInInspector]
        public NavMeshAgent agent;
        private LevelManager levelManager;

        private float chaseTimer = 0f; //  Timer to wait before returning to patrolling
        public float chaseDuration = 3f; //  Time to wait before returning to patrolling

        //private int playerNoise = 0;
        private float initialSpeed = 0;
        public float chaseSpeed = 5f;

        private float slowTimer;
        private float stunTimer;
        private bool isMoving = false;
        private bool isChasing = false;

        [SerializeField, Header("Debuffs")]
        private float slowTime = 3.5f;

        public float slowedSpeed { get => agent.speed / 4; }

        private bool isSlowed;
        private float stepInterval = 0.5f;
        private float stepTimer = 0f;
        
        [SerializeField]
        private float stunTime = 3.5f;

        private bool isStunned;
        private bool IsStunned
        {
            get => isStunned;
            set
            {
                if (value)
                {
                    stunTimer = stunTime;
                    agent.speed = 0;
                }
                else
                {
                    stunTimer = 0;
                    agent.speed = IsSlowed ? slowedSpeed : initialSpeed;
                }

                isStunned = value;
            }
        }

        [SerializeField] 
        private Material lightMaterial;
       
        [Header("Sounds")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip walkingSound;
        [Range(0, 1)]
        public float walkingVolume = 1f;
        public AudioClip hitSound;
        [Range(0, 1)]
        public float hitVolume = 1f;
        public AudioClip spot;
        [Range(0, 1)]
        public float spotVolume = 1f;
        public AudioClip chaseAmbient;
        [Range(0, 1)]
        public float chaseAmbientVolume = 1f;
        public AudioClip notChaseMusic;
        [Range(0, 1)]
        public float notChaseMusicVolume = 1f;

        private bool IsSlowed
        {
            get => isSlowed;
            set
            {
                if (value)
                {
                    slowTimer = slowTime;
                    agent.speed = slowedSpeed;
                }
                else
                {
                    slowTimer = 0;
                    agent.speed = initialSpeed;
                }

                isSlowed = value;
            }
        }
        #region Lifecycle

        private void Awake()
        {
            levelManager = LevelManager.instance;
            levelManager.onSpawn += HandlePlayerSpawn;
        }

        private void Start()
        {
            patrol = GetComponent<EnemyPatrol>();
            agent = GetComponent<NavMeshAgent>();
            initialSpeed = agent.speed; // Save the initial speed of the agent
        }

        private void Update()
        {

            isMoving = agent.velocity.magnitude > 0.1f; // Ceck velocity for walking SoundFX

            if (isMoving)
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= stepInterval)
                {
                     AudioManager.instance.PlaySoundClip3D(walkingSound, this.transform, audioMixerGroup, walkingVolume, 1f, 10f);
                    stepTimer = 0f;
                }
            }

            if (player.noiseLevel == 0)
            {
                hearing.ChangeHearingDistance(0);
            }

            if (player.noiseLevel == 1)
            {
                hearing.ChangeHearingDistance(hearingCrouch);
            }

            if (player.noiseLevel == 2)
            {
                hearing.ChangeHearingDistance(hearingWalk);
            }


            if (player.noiseLevel == 3)
            {
                hearing.ChangeHearingDistance(hearingRun);
            }

            if (IsSlowed)
            {
                if (slowTimer > 0.01f)
                {
                    slowTimer -= Time.deltaTime;              
                }
                else
                {
                    IsSlowed = false;
                }
            }

            if (IsStunned)
            {
                if (stunTimer > 0.01f)
                    stunTimer -= Time.deltaTime;
                else
                {
                    IsStunned = false;
                }
            }

            if (vision.CanSeePlayer() || hearing.CanHearPlayer())
            {
                ChasePlayer();
                chaseTimer = chaseDuration; // Reset the timer if the player is detected
            }
            else if (chaseTimer > 0)
            {
                chaseTimer -= Time.deltaTime;
                if (chaseTimer <= 0)
                {
                    ReturnToPatrol();
                }
            }

            if (Vector3.Distance(player.transform.position, transform.position) < 1.5f)
            {
                levelManager.OnPlayerGotCaught();
                Destroy(this);
            }
        }

        private void OnDestroy()
        {
            lightMaterial.SetColor("_EmissionColor", Color.white);
        }
        #endregion

        #region Public Methods

        public void Slow()
        {
            IsSlowed = true;
        }
        #endregion

        #region Private Methods

        private void HandlePlayerSpawn()
        {
            player = levelManager.GetPlayer();
            vision.player = player.transform;
            hearing.player = player.transform;
        }

        /* AI */

        private void ChasePlayer()
        {
            if (!isChasing)
            {
                AudioManager.instance.PlaySoundClip3D(spot, this.transform, audioMixerGroup, spotVolume, 1f, 10f);
                AudioManager.instance.PlaySound2DAmbient(chaseAmbient, chaseAmbientVolume);
                isChasing = true;
            }
            patrol.enabled = false; // Stop patrolling
            if (isSlowed)
            {
                stepInterval = 3.5f;
            }
            else
            {
                stepInterval = 0.3f;
            }

            agent.SetDestination(player.transform.position);
            if (!IsSlowed && !isStunned)
                agent.speed = chaseSpeed;
            
            GetComponentInChildren<Light>().color = Color.red;
            lightMaterial.SetColor("_EmissionColor", Color.red);
        }

        private void ReturnToPatrol()
        {
            AudioManager.instance.PlaySound2DAmbient(notChaseMusic, notChaseMusicVolume);
            GetComponentInChildren<Light>().color = Color.white;
            lightMaterial.SetColor("_EmissionColor", Color.white);
            
            isChasing = false;
            stepInterval = 0.5f;
            patrol.enabled = true; //  Enable patrolling
            if (!IsSlowed && !isStunned)
                agent.speed = initialSpeed;
        }

        private void Stun()
        {
            IsStunned = true;
        }

        /* PHYSICS */

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Projectile"))
            {
                AudioManager.instance.PlaySoundClip3D(hitSound, this.transform, audioMixerGroup, hitVolume, 1f, 10f);
                Stun();

                Destroy(collision.gameObject);
            }
        }
        #endregion
    }
}
