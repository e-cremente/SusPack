using UnityEngine;
using InteractionSystem;
using PlayerAssembly;
using WeaponSystem;
using UnityEngine.Audio;

namespace Objects
{
    public class Ammo : MonoBehaviour, IInteractable
    {
        private Weapon weapon;
        public AudioMixerGroup audioMixerGroup;
        public AudioClip pickupSound;
        public float pickupVolume = 1f;

        public void InteractedWith(PlayerInteraction interactedFrom)
        {
            weapon = interactedFrom.gameObject.GetComponent<Player>().weapon;
            if (weapon.secondaryMagPresent)
                return;

            weapon.AddAmmo();
            AudioManager.instance.PlaySoundClip3D(pickupSound, this.transform, audioMixerGroup, pickupVolume);

            Destroy(gameObject);
        }
    }
}
