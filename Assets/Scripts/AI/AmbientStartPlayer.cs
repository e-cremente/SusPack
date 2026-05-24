using UnityEngine;
using UnityEngine.Audio;

namespace AI
{
    public class AmbientStartPlayer : MonoBehaviour
    {

        public AudioClip ambientSound;
        [Range(0.0f, 1.0f)]
        public float volume = 1.0f;
        public AudioMixerGroup mixerGroupVoice;
        public AudioClip voiceSound;
        [Range(0.0f, 1.0f)]
        public float voiceVolume = 1.0f;
        // Start is called before the first frame update
        void Start()
        {
        AudioManager.instance.PlaySound2DAmbient(ambientSound, volume);
         AudioManager.instance.PlaySound2D(voiceSound, mixerGroupVoice, voiceVolume);
        }
    }
}
