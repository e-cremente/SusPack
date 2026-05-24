using UnityEngine;
using UnityEngine.UI;
using InputAssembly;
using UnityEngine.Audio;
namespace Flow
{
    public class LosingScreenManager : MonoBehaviour
    {
        #region Public Variables
        #endregion
        #region Private Variables
        
        [SerializeField]
        private Button returnToMenuButton;
        
        [SerializeField]
        private Button restartButton;

        [SerializeField]
        private RectTransform timerRanOffBackground;
        [SerializeField]
        private RectTransform playerCaughtBackground;

        private bool timerRanOff;
        
        private InputManager inputManager;

        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip losingSound;
        [Range(0, 1)]
        public float losingSoundVolume = 1f;


        #endregion
        #region Lifecycle


        public void LinkToInput(InputManager inputManager)
        {
            this.inputManager = inputManager;
        }



        private void Start()
        {
            returnToMenuButton.onClick.AddListener(UtilityFunctions.LoadMenu);
            restartButton.onClick.AddListener(UtilityFunctions.LoadMainLevel);
        }

        private void OnEnable()
        {
            Cursor.visible = true;
            if (timerRanOff)
                timerRanOffBackground.gameObject.SetActive(true);
            else
                playerCaughtBackground.gameObject.SetActive(true);
            AudioManager.instance.StopAllSounds();
            AudioManager.instance.PlaySound2D(losingSound, audioMixerGroup, losingSoundVolume);
            // inputManager.uiControls = false; TO DO
            // inputManager.playerControls = false; TO DO
        }

        private void OnDisable()
        {
            AudioManager.instance.PlayAllSounds();
            timerRanOffBackground.gameObject.SetActive(false);
            playerCaughtBackground.gameObject.SetActive(false);
            // inputManager.uiControls = true; TO DO
            // inputManager.playerControls = true; TO DO
        }
        #endregion
        #region Public Methods

        public void UpdateLossReason(bool timerRanOff)
        {
            this.timerRanOff = timerRanOff;
        }
        #endregion
    }
}
