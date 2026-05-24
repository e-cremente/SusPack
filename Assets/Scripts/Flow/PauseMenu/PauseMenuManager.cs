using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using InputAssembly;
using UnityEngine.Audio;

namespace Flow
{
    public class PauseMenuManager : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text pauseText;
        [SerializeField]
        private string pauseTextLabel = "PAUSE";

        [Header("Buttons")]
        [SerializeField]
        private Button resumeButton;
        [SerializeField] 
        private Button settingsButton;
        [SerializeField]
        private Button controlsButton;
        [SerializeField]
        private Button audioButton;
        [SerializeField]
        private Button returnToMenuButton;
        [SerializeField]
        private Button settingsBackToMenu;
        [SerializeField]
        private Button controlsBack;
        [SerializeField]
        private Button audioBack;

        [Header("Slider")]
        [SerializeField]
        private Slider mouseSensitivitySlider;
        [SerializeField]
        private TMP_Text mouseSensitivityText;

        public Slider slider
        {
            get
            {
                return mouseSensitivitySlider;
            }
        }


        [SerializeField]
        private Slider ambientAudioSlider;
        [SerializeField]
        private Slider sfxAudioSlider;
        [SerializeField]
        private Slider voiceAudioSlider;
        [SerializeField]
        private AudioMixer audioMixer;

        [Header("Toggles")]
        [SerializeField]
        private Toggle invertX;
        [SerializeField]
        private Toggle invertY;

        [Header("Canvases")]
        [SerializeField]
        private RectTransform safeArea;
        [SerializeField]
        private RectTransform settingsMenu;
        [SerializeField]
        private RectTransform controlsMenu;
        [SerializeField]
        private RectTransform audioMenu;

        [System.NonSerialized]
        public InputManager inputManager;

        public bool canMovePlayer = false;

        void Start()
        {
            gameObject.SetActive(false);
            pauseText.text = pauseTextLabel;

            float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 0);
            if (sensitivity != 0)
            {
                mouseSensitivitySlider.value = sensitivity;
            }

            int xInverted = PlayerPrefs.GetInt("InvertX", 0);
            if (invertX.isOn && xInverted == 0)
                invertX.SetIsOnWithoutNotify(false);
            else if (!invertX.isOn && xInverted == 1)
                invertX.SetIsOnWithoutNotify(true);

            int yInverted = PlayerPrefs.GetInt("InvertY", 0);
            if (invertY.isOn && yInverted == 0)
                invertY.SetIsOnWithoutNotify(false);
            else if (!invertY.isOn && yInverted == 1)
                invertY.SetIsOnWithoutNotify(true);

            returnToMenuButton.onClick.AddListener(UtilityFunctions.LoadMenu);
            //returnToMenuButton.onClick.AddListener(UtilityFunctions.LoadMainLevel);
            resumeButton.onClick.AddListener(Resume);
            settingsButton.onClick.AddListener(OpenSettings);
            audioButton.onClick.AddListener(OpenAudioSettings);
            settingsBackToMenu.onClick.AddListener(CloseSettings);
            audioBack.onClick.AddListener(BackToSettingsFromAudio);
            controlsButton.onClick.AddListener(OpenControlsMenu);
            controlsBack.onClick.AddListener(BackToSettingsFromControls);

            // Slider Audio
            ambientAudioSlider.value = audioMixer.GetFloat("ambientVolume", out float ambientVolume) ? Mathf.Pow(10, ambientVolume / 20) : 1;
            sfxAudioSlider.value = audioMixer.GetFloat("soundFXVolume", out float sfxVolume) ? Mathf.Pow(10, sfxVolume / 20) : 1;
            voiceAudioSlider.value = audioMixer.GetFloat("voiceOverVolume", out float voiceVolume) ? Mathf.Pow(10, voiceVolume / 20) : 1;
            
        }

        void Update()
        {
            mouseSensitivityText.text = mouseSensitivitySlider.value.ToString();
        }

        public void PauseGame()
        {
            Cursor.visible = true;
            Time.timeScale = 0;
            gameObject.SetActive(true);
            AudioManager.instance.PauseAllSounds();
        }

        private void Resume()
        {
            Cursor.visible = false;
            Time.timeScale = 1;
            gameObject.SetActive(false);
            if(canMovePlayer)
            inputManager.playerControls = true;
            AudioManager.instance.PlayAllSounds();
        }
        private void OpenSettings()
        {
            safeArea.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(true);
        }

        private void OpenAudioSettings()
        {
            audioMenu.gameObject.SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }

        private void OpenControlsMenu()
        {
            controlsMenu.gameObject.SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }

        private void CloseSettings()
        {
            safeArea.gameObject.SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }

        private void BackToSettingsFromAudio()
        {
            audioMenu.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(true);
        }

        private void BackToSettingsFromControls()
        {
            controlsMenu.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(true);
        }
    }
}
