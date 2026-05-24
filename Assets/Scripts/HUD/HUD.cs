using UnityEngine;
using UnityEngine.UI;

namespace HUDSystem
{
    public class HUD : MonoBehaviour
    {
        #region Public Variables

        public Text exitPromptText;
        
        [Header("Packages")]
        public Text collectedPackagesText;
        [Header("Timer")]
        public Text timerText;
        [Header("Timer"), Tooltip("Amount of time for the timer, in seconds")]
        public float timerLength = 600;
        [Header("Ammo")]
        public Text ammoText;
        [Header("Ammo")]
        public Image ammoMagImage;
        [Header("Weapon")]
        public Image shotCooldownImage;
        [Header("Interaction")]
        public Text interactionPromptText;
        #endregion
    }
}