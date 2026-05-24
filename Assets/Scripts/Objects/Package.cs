using InteractionSystem;

using UnityEngine;
using UnityEngine.Audio;

namespace Objects
{
    public class Package : MonoBehaviour, IInteractable
    {
        #region Public Events

        public delegate void CollectedDelegate();

        public event CollectedDelegate Collected;

        public delegate void PackageSpawnedDelegate();
        public event PackageSpawnedDelegate PackageSpawned;

        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip pickupSound;
        public float pickupVolume = 1f;
        #endregion
        #region Public Methods

        public void InteractedWith(PlayerInteraction i)
        {
            Collected?.Invoke();
            AudioManager.instance.PlaySoundClip3D(pickupSound, this.transform, audioMixerGroup, pickupVolume);
           // StartScene.instance.PlayAudioPackage();
           PackageSpawned?.Invoke();
            Destroy(gameObject);
        }
        #endregion
    }
}
