using UnityEngine;
using UnityEngine.UI;

namespace Flow
{
    public class CameraSettings : MonoBehaviour
    {
        private Slider slider;

        public delegate void UpdatedSensitivityEvent(float amount);
        public event UpdatedSensitivityEvent SensitivityChanged;

        public delegate void InvertXEvent();
        public event InvertXEvent XInverted;

        public delegate void InvertYEvent();
        public event InvertYEvent YInverted;

        void Awake()
        {
            MainMenuManager mainMenu = GetComponent<MainMenuManager>();
            if (mainMenu != null)
                slider = mainMenu.slider;
            else
            {
                PauseMenuManager pauseMenu = GetComponent<PauseMenuManager>();
                slider = pauseMenu.slider;
            }
        }

        public void UpdateSensitivity()
        {
            PlayerPrefs.SetFloat("Sensitivity", slider.value);
            SensitivityChanged?.Invoke(slider.value);
        }

        public void InvertX()
        {
            int inverted = PlayerPrefs.GetInt("InvertX", 0);
            if (inverted == 0)
            {
                PlayerPrefs.SetInt("InvertX", 1);
            }
            else
            {
                PlayerPrefs.SetInt("InvertX", 0);
            }
            XInverted?.Invoke();
        }

        public void InvertY()
        {
            int inverted = PlayerPrefs.GetInt("InvertY", 0);
            if (inverted == 0)
            {
                PlayerPrefs.SetInt("InvertY", 1);
            }
            else
            {
                PlayerPrefs.SetInt("InvertY", 0);
            }
            YInverted?.Invoke();
        }
    }
}
