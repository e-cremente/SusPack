using InputAssembly;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Flow
{
    public class WinningScreenManager : MonoBehaviour
    {
        #region Private Variables
        
        [SerializeField]
        private Button returnToMenuButton;
        private InputManager inputManager;


        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip winSound;
        [Range(0, 1)]
        public float winSoundVolume = 1f;

        #endregion
        #region Lifecycle

        private void Start()
        {
            returnToMenuButton.onClick.AddListener(UtilityFunctions.LoadMenu);
        }

        private void OnEnable()
        {
            Cursor.visible = true;
            AudioManager.instance.StopAllSounds();
            AudioManager.instance.PlaySound2D(winSound, audioMixerGroup, winSoundVolume);
            //  inputManager.uiControls = false; TO DO
            // inputManager.playerControls = false; TO DO
        }

        private void OnDisable()
        {
            AudioManager.instance.PlayAllSounds();
            //   inputManager.uiControls = true; TO DO
            //  inputManager.playerControls = true; TO DO
        }

        public void LinkToInput(InputManager inputManager)
        {
            this.inputManager = inputManager;
        }
        #endregion
    }
}
