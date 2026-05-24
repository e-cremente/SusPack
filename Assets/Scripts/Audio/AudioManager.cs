using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField]
    private AudioSource audioSourceExternal;

    private List<AudioSource> activeAudioSources = new List<AudioSource>();
    private AudioMixerGroup defaultGroup;


    [SerializeField]
    private AudioMixer audioMixer; // Mixer Reference

    [SerializeField]
    private AudioMixerGroup sfxGroup; // 

    [SerializeField]
    private AudioMixerGroup musicGroup; // 

    [SerializeField]
    private AudioMixerGroup ambientGroup; // 

    [SerializeField]
    private AudioMixerGroup voiceGroup; // 

    [SerializeField]
    private AudioMixerGroup masterGroup; // 

    private AudioSource ambientPlayer;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }

        defaultGroup = masterGroup;
        
        ambientPlayer = gameObject.AddComponent<AudioSource>();
    }

    public void PlaySound2DAmbient(AudioClip audioClip, float volume = 1)
    {
        if (ambientPlayer.isPlaying)
        { 
            // Stop the previous audio
            ambientPlayer.Stop();
        }
    

        // Configures and plays the audio
        ambientPlayer.clip = audioClip;
        ambientPlayer.loop = true;
        ambientPlayer.spatialBlend = 0.0f; // 2D audio
        ambientPlayer.outputAudioMixerGroup = ambientGroup;
        ambientPlayer.volume = volume;
        ambientPlayer.Play();
     

        // Destroy the GameObject after the clip duration
        float audioClipLength = ambientPlayer.clip.length;
        StartCoroutine(RemoveFromActiveList(ambientPlayer, audioClipLength)); // Removes from the list after the clip duration
    }
   

    public void PlaySoundClip3D(AudioClip audioClip, Transform parent, AudioMixerGroup group, float volume = 1, float minDistance = 1f, float maxDistance = 5f)
    {
        // Instantiate the AudioSource as a child of the parent
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero;  // Position at the center of the parent

        // Configures and plays the audio
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;


        if (group != null)
        {
            audioSource.outputAudioMixerGroup = group;
        } else
        { 
            audioSource.outputAudioMixerGroup = defaultGroup;
        }
        audioSource.volume = volume;
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration
    }

    public void PlaySoundClipLoop3D(AudioClip audioClip, Transform parent, AudioMixerGroup group, float volume = 1, float minDistance = 1f, float maxDistance = 5f)
    {
        // Instantiate the AudioSource as a child of the parent
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero; // Center the audio position

        // Configure and play the audio in loop
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.loop = true;
        audioSource.volume = volume;

        if (group != null)
        {
            audioSource.outputAudioMixerGroup = group;
        }
        else
        {
            audioSource.outputAudioMixerGroup = defaultGroup;
        }


        // Play the audio
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Add to list
    }

    public void PlayRandomSoundClip3D(AudioClip[] audioClips, Transform parent, AudioMixerGroup group, float minDistance = 1f, float maxDistance = 5f)
    {
        // Random clip
        AudioClip randomAudioClip = audioClips[Random.Range(0, audioClips.Length)];

        // Instantiate audio source
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero; // Position at the center of the parent





        // Configure and play audio
        audioSource.clip = randomAudioClip;



        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;

        if (group != null)
        {
            audioSource.outputAudioMixerGroup = group;
        }
        else
        {
            audioSource.outputAudioMixerGroup = defaultGroup;
        }



        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration



    }
    public void PlaySound2D(AudioClip audioClip, AudioMixerGroup group, float volume = 1)
    {
        // Instantiate the AudioSource
        AudioSource audioSource = Instantiate(audioSourceExternal);
        audioSource.transform.localPosition = Vector3.zero;  // Position at the center of the parent

        // Configures and plays the audio
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 0.0f; // 2D audio
        audioSource.outputAudioMixerGroup = group;
        audioSource.volume = volume;
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration
    }

  
    public void PlaySoundClip3D(AudioClip audioClip, Transform parent, float minDistance = 1f, float maxDistance = 5f)
    {
        // Instantiate the AudioSource as a child of the parent
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero;  // Position at the center of the parent

        // Configures and plays the audio
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.outputAudioMixerGroup = defaultGroup;
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration
    }

    public void PlaySoundClip3D(AudioClip audioClip, Transform parent, float volume = 1, float minDistance = 1f, float maxDistance = 5f)
    {
        // Instantiate the AudioSource as a child of the parent
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero;  // Position at the center of the parent

        // Configures and plays the audio
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.outputAudioMixerGroup = defaultGroup;
        audioSource.volume = volume;
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration
    }

    public void PlaySoundClipLoop3D(AudioClip audioClip, Transform parent,float minDistance = 1f, float maxDistance = 5f)
    {
        // Instantiate the AudioSource as a child of the parent
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero; // Center the audio position

        // Configure and play the audio in loop
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.outputAudioMixerGroup = defaultGroup;
        audioSource.loop = true;




        // Play the audio
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Add to list
    }

    public void PlayRandomSoundClip3D(AudioClip[] audioClips, Transform parent, float minDistance = 1f, float maxDistance = 5f)
    {
        // Random clip
        AudioClip randomAudioClip = audioClips[Random.Range(0, audioClips.Length)];

        // Instantiate audio source
        AudioSource audioSource = Instantiate(audioSourceExternal, parent);
        audioSource.transform.localPosition = Vector3.zero; // Position at the center of the parent





        // Configure and play audio
        audioSource.clip = randomAudioClip;



        audioSource.spatialBlend = 1.0f; // 3D audio
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.outputAudioMixerGroup = defaultGroup;
        audioSource.Play();
        activeAudioSources.Add(audioSource); // Addes to the list

        // Destroy the GameObject after the clip duration
        float audioClipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, audioClipLength);
        StartCoroutine(RemoveFromActiveList(audioSource, audioClipLength)); // Removes from the list after the clip duration



    }

    public void StopAllSounds()
    {
        foreach (AudioSource source in activeAudioSources)
        {
            if (source != null)
            {
                source.Stop();
                Destroy(source.gameObject);
            }
        }
        activeAudioSources.Clear();
    }

    public void PauseAllSounds()
    {
        foreach (AudioSource source in activeAudioSources)
        {
            if (source != null)
            {
                source.Pause();
            }
        }
    }

    public void PlayAllSounds()
    {
        foreach (AudioSource source in activeAudioSources)
        {
            if (source != null)
            {
                source.Play();
               
            }
        }
      
    }

    private IEnumerator RemoveFromActiveList(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        activeAudioSources.Remove(source);
    }
}
