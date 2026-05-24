using UnityEngine;
using Time = UnityEngine.Time;
using WeaponSystem;
using UnityEngine.Audio;

namespace PlayerAssembly
{
    [RequireComponent(typeof(CharacterController))]
    public class Player : MonoBehaviour
    {
        [Header("Scale Attributes / ! When changing these values, the code needs to be retouched !")]
        [Range(1.0f, 3.0f)]
        public float standingHeight = 1.8f;
        [Range(0.3f, 2f)]
        public float crouchingHeight = 0.8f;
        [Range(0.5f, 1.5f)]
        public float fatness = 0.8f;

        [Header("Speed attributes")]
        [Min(0.1f)]
        public float walkSpeed = 3f;
        [Min(0.1f)]
        public float runSpeed = 4.5f;
        [Min(0.1f)]
        public float crouchSpeed = 1.5f;
        [System.NonSerialized]
        public float currentSpeed;
        [System.NonSerialized]
        public Vector3 movementRelativeToCamera;

        [Min(0.1f)]
        public float cameraOffsetHeightStanding = 1.6f;
        [Min(0.1f)]
        public float cameraOffsetHeightCrouched = 0.6f;
        [Min(0.1f)]
        [Header("The time required to crouch and/or stand")]
        public float lerpingDuration = 0.5f;

        //  Crouch Lerping variables
        private bool isCrouching = false;
        private bool isStanding = false;
        private bool isCrouched = false;
        private bool justChanged = false;
        private float timePassed = 0.0f;

        [Header("Arm controller")]
        [SerializeField]
        private GameObject arm;

        //Gravity variables
        [Header("Gravity variables")]
        public float gravityValue = -9.81f;
        private float verticalSpeed;

        [Header("Camera variables")]
        public Transform cameraOffset;
        public Weapon weapon;

        [Header("Pluriball impulse noise")]
        public float pluriballImpulseTime = 0.3f;
        [Min(1)]
        public int pluriballAugmentedNoiseValue = 1;

        private bool forceStand = false;
        public bool canStand
        {
            get
            {
                Ray ray = new Ray(
                        transform.TransformPoint(transform.up * (0.5f * controller.height)),
                        Vector3.up
                    );
                return !Physics.SphereCast(ray, controller.radius, controller.height);
            }
        }

        //  Noise variables
        private int _noiseLevel;

        [System.NonSerialized]
        public float currentPluriballImpulseTime = 0.0f;      

        public int noiseLevel
        {
            get
            {
                return _noiseLevel;
            }
            set
            {
                _noiseLevel = value;
            }
        }

        private CharacterController controller;
        private Vector3 currentMovementToDo;
        private Camera firstPersonCamera;
        private LayerMask mask;


        [Header("Sound")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip[] footstep;
        [Range(0, 1)]
        public float footstepVolume = 0.5f;
        private bool isMoving = false;
        
        private float stepInterval = 0.7f;
        private float stepTimer = 0f;


        void Awake()
        {
            firstPersonCamera = Camera.main;
            arm.transform.SetParent(firstPersonCamera.transform, false);
            currentSpeed = walkSpeed;
            controller = GetComponent<CharacterController>();
            SetCameraOffset(cameraOffsetHeightStanding);
            mask = LayerMask.GetMask("Default", "Obstacle");
        }

        void FixedUpdate()
        {
            if(controller.isGrounded)
            {
                verticalSpeed = 0;
            }
                verticalSpeed += gravityValue * Time.deltaTime;
        }

        /*
        private void OnDrawGizmos()
        {
            Gizmos.DrawSphere((transform.TransformPoint(controller.center) + transform.up * (0.5f * controller.height - 0.001f) + (Vector3.up * controller.radius)), controller.radius);
        }
        */

        void Update()
        {
        
            isMoving = movementRelativeToCamera.magnitude > 1f; // Ceck velocity for walking SoundFX

            if (isMoving)
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= stepInterval)
                {
                    AudioManager.instance.PlaySound2D(footstep[Random.Range(0, footstep.Length)], audioMixerGroup, footstepVolume);
                    stepTimer = 0f;
                }
            }

            //  Check if arm/weapon is clipping through something
            RaycastHit hit;

            weapon.forcedProjectileSpawn = Physics.Raycast(cameraOffset.position, (weapon.transform.position - cameraOffset.position).normalized, out hit, (weapon.transform.position - cameraOffset.position).magnitude, mask);

            if (weapon.forcedProjectileSpawn)
            {
                weapon.forcedProjectileSpawnPosition = hit.point - (weapon.transform.position - cameraOffset.transform.position).normalized * 0.5f;
            }
                       
            //Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * 5);

            movementRelativeToCamera = firstPersonCamera.transform.right * currentMovementToDo.x + transform.forward * currentMovementToDo.z;
            movementRelativeToCamera.y = 0f;

            if (movementRelativeToCamera == Vector3.zero)
                noiseLevel = 0;
            else if(currentSpeed == crouchSpeed)
                noiseLevel = 1;
            else if (currentSpeed == walkSpeed)
                noiseLevel = 2;
            else if (currentSpeed == runSpeed)
                noiseLevel = 3;

            if(currentPluriballImpulseTime > 0)
            {
                currentPluriballImpulseTime -= Time.deltaTime;
                if(noiseLevel > 0)
                {
                    noiseLevel += pluriballAugmentedNoiseValue;
                }
            }
            else
            {
                currentPluriballImpulseTime = 0.0f;
            }

            movementRelativeToCamera.y += verticalSpeed;
            controller.Move(movementRelativeToCamera * currentSpeed * Time.deltaTime);

            if(forceStand && canStand)
            {
                forceStand = false;
                Stand();
            }

            if ((isCrouching || (isStanding && canStand)) && timePassed <= lerpingDuration)
            {
                if(justChanged)
                {
                    justChanged = false;
                    if(timePassed > 0)
                        timePassed = lerpingDuration - timePassed;
                }
                float factor = timePassed / lerpingDuration;
                float lerpedCameraOffset = 0.0f;
                if (isCrouching)
                    lerpedCameraOffset = Mathf.Lerp(cameraOffsetHeightStanding, cameraOffsetHeightCrouched, InOutCubic(factor)); 
                else if (isStanding)
                    lerpedCameraOffset = Mathf.Lerp(cameraOffsetHeightCrouched, cameraOffsetHeightStanding, InOutCubic(factor));
                timePassed += Mathf.Min(Time.deltaTime, lerpingDuration - timePassed);
                SetCameraOffset(lerpedCameraOffset);
            }

            if (timePassed >= lerpingDuration)
            {
                if (isCrouching)
                {
                    isCrouching = false;
                    isCrouched = true;
                }
                if (isStanding)
                {
                    isStanding = false;
                    //isStood = true;
                }
                timePassed = 0.0f;
            }
           
        }

        public void Move(Vector3 movement)
        {
            currentMovementToDo = movement;
        }

        
        private void OnGUI()
        {
            GUILayout.BeginVertical();
            /*
            GUILayout.Box($"isCrouching: {isCrouching}");
            GUILayout.Box($"isCrouched: {isCrouched}");
            GUILayout.Box($"isSprinting: {isSprinting}");
            GUILayout.Box($"isStanding: {isStanding}");
            GUILayout.Box($"isStood: {isStood}");
            GUILayout.Box($"currentSpeed: {currentSpeed}");
            GUILayout.Box($"canStand: {canStand}");        
            GUILayout.Box($"noiseLevel: {noiseLevel}");
            GUILayout.Box($"forcedProjectileSpawn: {weapon.forcedProjectileSpawn}");
            */
            GUILayout.EndVertical();    
        }
        

        public void Crouch() 
        {
            if (!canStand)
            {
                forceStand = false;
                return;
            }

            isCrouching = true;
            isStanding = false;
            justChanged = true;
            controller.height = crouchingHeight;
            controller.center = new Vector3(0f, 0.4f, 0f);
            currentSpeed = crouchSpeed;
            stepInterval = 1.0f;
        }
        public void TryToStand()
        {
            if (!canStand)
            {
                forceStand = true;
                return;
            }

            Stand();
        }

        private void Stand()
        {
            isStanding = true;
            isCrouching = false;
            isCrouched = false;
            justChanged = true;
            controller.height = standingHeight;
            controller.center = new Vector3(0f, 0.9f, 0f);
            currentSpeed = walkSpeed;
            stepInterval = 0.7f;
        }

        public void Sprint()
        {
            if (isCrouched || isCrouching) 
                return;

            currentSpeed = runSpeed;
            stepInterval = 0.4f;
        }

        public void Walk()
        {
            if (isCrouched || isCrouching)
                return;

            currentSpeed = walkSpeed;
            stepInterval = 0.7f;
        }

        private void SetCameraOffset(float newCameraOffset)
        {
            cameraOffset.localPosition = new Vector3(0f, newCameraOffset, 0f);
        }

        private float InCubic(float t) => t * t * t;
        private float InOutCubic(float t)
        {
            if (t < 0.5) return InCubic(t * 2) / 2;
            return 1 - InCubic((1 - t) * 2) / 2;
        }
    }
}
