using UnityEngine;
using UnityEngine.Audio;

namespace WeaponSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        #region Public Variables
        #endregion
        #region Private Variables

       


        [SerializeField]
        private GameObject bubbleWrapTilePrefab;

        [SerializeField]
        private float projectileSpeed = 20f;

        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip bounceSound;
        [Range(0, 1)]
        public float bounceVolume = 1f;
        public AudioClip openOnFloorSound;
        [Range(0, 1)]
        public float openOnFloorVolume = 1f;


        // [System.NonSerialized]
        // public Transform shootDirection;
        private Camera cam;
        private Rigidbody rb;
        #endregion
        #region Lifecycle

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            cam = Camera.main;
        }

        private void Start()
        {
            rb.AddForce(cam.transform.forward * projectileSpeed + cam.transform.up * 0.4f + cam.transform.right * -0.2f, ForceMode.Impulse);
        }
        #endregion
        #region Public Methods
        #endregion
        #region Private Methods

        private void OnCollisionEnter(Collision other)
        {
            Debug.Log($"Hit {other.gameObject.name}");

            if (/*other.GetContact(0).point.y < 1.1f && */other.gameObject.CompareTag("Floor"))
            {
                Instantiate(bubbleWrapTilePrefab, other.GetContact(0).point + Vector3.up * 0.05f, Quaternion.identity);
                AudioManager.instance.PlaySoundClip3D(openOnFloorSound,this.transform, audioMixerGroup, openOnFloorVolume);
                Destroy(gameObject);
            }
            else
            {
                AudioManager.instance.PlaySoundClip3D(bounceSound, this.transform, audioMixerGroup, bounceVolume);
            }
        }
        #endregion
    }
}
