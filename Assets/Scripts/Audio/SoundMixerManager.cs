using UnityEngine;
using UnityEngine.Audio;

namespace Audio
{
    public class SoundMixerManager : MonoBehaviour
    {
        [SerializeField]
        private AudioMixer audioMixer;

        private void Start()
        {
            Debug.Log("SoundMixerManager Start");
            audioMixer.SetFloat("masterVolume", PlayerPrefs.GetFloat("masterVolume", 0));
            audioMixer.SetFloat("musicVolume", PlayerPrefs.GetFloat("musicVolume", 0));
            audioMixer.SetFloat("soundFXVolume", PlayerPrefs.GetFloat("soundFXVolume", 0));
            audioMixer.SetFloat("ambientVolume", PlayerPrefs.GetFloat("ambientVolume", 0));
            audioMixer.SetFloat("voiceOverVolume", PlayerPrefs.GetFloat("voiceOverVolume", 0));
        }

        public void SetMasterVolume(float volume)
        {
            audioMixer.SetFloat("masterVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("masterVolume", Mathf.Log10(volume) * 20);
        }

        public void SetMusicVolume(float volume)
        {
            audioMixer.SetFloat("musicVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("musicVolume", Mathf.Log10(volume) * 20);
        }

        public void SetSFXVolume(float volume)
        {
            audioMixer.SetFloat("soundFXVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("soundFXVolume", Mathf.Log10(volume) * 20);
        }

        public void SetAmbientVolume(float volume)
        {
            audioMixer.SetFloat("ambientVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("ambientVolume", Mathf.Log10(volume) * 20);
        }

        public void SetVoiceVolume(float volume)
        {
            audioMixer.SetFloat("voiceOverVolume", Mathf.Log10(volume) * 20);
            PlayerPrefs.SetFloat("voiceOverVolume", Mathf.Log10(volume) * 20);
        }

    }
}

