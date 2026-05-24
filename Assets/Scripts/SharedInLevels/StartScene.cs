using Flow;
using HUDSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace SharedInLevels
{


    public class StartScene : MonoBehaviour
    {
     //   public static StartScene instance; 

        [Header("Audio")]
        public AudioMixerGroup mixerGroupforVoice;
        public AudioClip[] packageVoice;
        [Range(0, 1)]
        public float volumeVoice = 1;
        public AudioClip[] VoiceOver;
        [Range(0, 1)]
        public float volumeVoiceOver = 1;
        public AudioClip ambient;
        [Range(0, 1)]
        public float volumeAmbient = 1;

        private int counterVoicePackage = 0;   
        private LevelManager levelManager;
        private ScreenFader screenFader;


        private void Awake()
        {
          levelManager = GetComponent<LevelManager>();
          // screenFader = FindObjectOfType<ScreenFader>();
        }

        private void Start()
        {
            screenFader = levelManager.hudInstance.GetComponent<ScreenFader>();
            
            AudioManager.instance.PlaySound2DAmbient(ambient, volumeAmbient);
            if (UtilityFunctions.skipStartScene == false)
            { 
                AudioManager.instance.PlaySound2D(VoiceOver[0], mixerGroupforVoice, volumeVoiceOver);
                // Start Courutine to play the rest of the voice over after the first one end
                StartCoroutine(PlayVoiceOver());
                UtilityFunctions.skipStartScene = true;
                
                // Block the player from moving
                levelManager.inputProperty.playerControls = false;
                
                StartCoroutine(ActivatePlayerMovement(screenFader.waitTime));
            }
            else
            {
                screenFader.HideBlackScreen();
                
                levelManager.pauseProperty.canMovePlayer = true;   
                levelManager.inputProperty.playerControls = true;
            }
        }
        
        IEnumerator ActivatePlayerMovement(float waitTime) {
            yield return new WaitForSeconds(waitTime);
            levelManager.pauseProperty.canMovePlayer = true;
            levelManager.inputProperty.playerControls = true;
        }
        
        public void PlayAudioPackage() {
            if (counterVoicePackage >= packageVoice.Length)
            {
                return;
            }
            else 
            { 
               AudioManager.instance.PlaySound2D(packageVoice[counterVoicePackage], mixerGroupforVoice, volumeVoice);
               counterVoicePackage++;
            }
         
        }

        IEnumerator PlayVoiceOver()
        {
            yield return new WaitForSeconds(VoiceOver[0].length);
            AudioManager.instance.PlaySound2D(VoiceOver[1], mixerGroupforVoice, volumeVoiceOver);
        }
    }
}
