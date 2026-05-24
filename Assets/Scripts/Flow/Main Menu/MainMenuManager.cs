using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


namespace Flow
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField]
        private LevelSelection levelSelection;
        [Header("Prefab")]
        [SerializeField]
        private LevelLoadButton levelLoadButtonPrefab;
        [Header("Layout")]
        [SerializeField]
        private RectTransform levelButtonsContainer;

        [Header("Buttons")]
        [SerializeField]
        private Button settingsButton;
        [SerializeField]
        private Button quitButton;
        [SerializeField]
        private Button settingsControls;
        [SerializeField]
        private Button settingsAudio;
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
        private RectTransform audioMenu;
        [SerializeField]
        private RectTransform controlsMenu;

        private List<LevelLoadButton> levelLoadButtonInstances = new List<LevelLoadButton>();

        [Header("Audio")]
        public AudioClip menuMusic;
        public AudioMixerGroup mixerGroup;


        // Start is called before the first frame update
        void Start()
        {
            PlayerPrefs.SetString("skipStartScene", "false");
            FillSelection();
            AudioManager.instance.PlaySound2D(menuMusic,mixerGroup);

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

            quitButton.onClick.AddListener(UtilityFunctions.Quit);
            settingsButton.onClick.AddListener(OpenSettings);
            settingsBackToMenu.onClick.AddListener(CloseSettings);
            audioBack.onClick.AddListener(BackToSettingsFromAudio);
            settingsAudio.onClick.AddListener(OpenAudioSettings);
            settingsControls.onClick.AddListener(OpenControlSettings);
            controlsBack.onClick.AddListener(BackToSettingsFromControls);

            // Slider Audio
            ambientAudioSlider.value = mixerGroup.audioMixer.GetFloat("ambientVolume", out float ambientVolume) ? Mathf.Pow(10, ambientVolume / 20) : 1;
            sfxAudioSlider.value = mixerGroup.audioMixer.GetFloat("soundFXVolume", out float sfxVolume) ? Mathf.Pow(10, sfxVolume / 20) : 1;
            voiceAudioSlider.value = mixerGroup.audioMixer.GetFloat("voiceOverVolume", out float voiceVolume) ? Mathf.Pow(10, voiceVolume / 20) : 1;
        }

        // Update is called once per frame
        void Update()
        {
            mouseSensitivityText.text = mouseSensitivitySlider.value.ToString();
        }

        private void FillSelection()
        {

            ClearSelection();

            foreach (LevelDescriptor levelDescriptor in levelSelection.availableLevels)
            {
                LevelLoadButton levelLoadButtonInstance = Instantiate<LevelLoadButton>(levelLoadButtonPrefab);

#if UNITY_EDITOR
                levelLoadButtonInstance.name = $"{levelDescriptor.displayName} Button";
#endif

                levelLoadButtonInstance.Setup(levelDescriptor);
                levelLoadButtonInstance.OnClick += HandleLevelLoadRequest;

                levelLoadButtonInstance.transform.SetParent(levelButtonsContainer, false);

                levelLoadButtonInstances.Add(levelLoadButtonInstance);

            }
        }

        private void ClearSelection()
        {
            foreach (LevelLoadButton button in levelLoadButtonInstances)
            {
                button.OnClick += HandleLevelLoadRequest;
                Destroy(button.gameObject);
            }

            levelLoadButtonInstances.Clear();
        }

        private void HandleLevelLoadRequest(LevelLoadButton levelLoadButton)
        {
            UtilityFunctions.LoadLevel(levelSelection.containerScenePath, levelLoadButton.level.scenePath);
        }

        private void OpenSettings()
        {
            safeArea.gameObject.SetActive(false);
            settingsMenu.gameObject.SetActive(true);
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

        private void OpenAudioSettings()
        {
            audioMenu.gameObject.SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }

        private void OpenControlSettings()
        {
            controlsMenu.gameObject.SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }
    }
}
