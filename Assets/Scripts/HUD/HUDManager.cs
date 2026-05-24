using System.Collections;
using UnityEngine;
using Objects;
using WeaponSystem;
using InteractionSystem;
using UnityEngine.UI;

namespace HUDSystem
{
    public class HUDManager : MonoBehaviour
    {
        #region Public Events

        public delegate void TimerRanOffDelegate();

        public event TimerRanOffDelegate TimerRanOff;    
        #endregion
        #region Public Variables
        
        [HideInInspector]
        public bool isTimerOn;
        #endregion
        #region Public Properties

        public PlayerInteraction PlayerInteractionRef { get; set; }
        #endregion
        #region Private Variables
        
        private int currentCollectedPackages;
        private int totalPackages;
        
        private float timeLeft;

        private float shootingCooldownTimer;
        private float shootingCDTimeLeft;
        
        private HUD hud;
        #endregion
        #region Lifecycle
        
        private void Start()
        {
            isTimerOn = true;
        }
        
        private void Update()
        {
            if (isTimerOn)
            {
                if (timeLeft > 0)
                {
                    timeLeft -= Time.deltaTime;
                    UpdateTimer(timeLeft);
                }
                else
                {
                    timeLeft = 0;
                    TimerRanOff?.Invoke();
                    isTimerOn = false;
                }
            }

            if (shootingCDTimeLeft > 0.01f)
            {
                shootingCDTimeLeft -= Time.deltaTime;
                hud.shotCooldownImage.fillAmount = Mathf.Lerp(1, 0, shootingCDTimeLeft/shootingCooldownTimer);
            }
            else
            {
                shootingCDTimeLeft = 0;
                hud.shotCooldownImage.fillAmount = 0;
            }
            
            // Showing the interaction prompt whenever the player is currently looking at an interactable object
            hud.interactionPromptText.enabled = PlayerInteractionRef.CurrentInteractable != null;
        }
        #endregion
        #region Public Methods
        
        // Method that gets called by the level manager (which handles the spawning of all relevant logic objects)
        // to get the reference to the hud in this script
        public void LinkToHUD(HUD hudToLink)
        {
            // Setting our hud reference from the level manager
            hud = hudToLink;
            
            // Initializing timer and packages
            hud.collectedPackagesText.text = $"0/{totalPackages}";
            timeLeft = hud.timerLength;
            hud.exitPromptText.enabled = false;
        }
        
        public void UpdatePackageCount(int packagesCount)
        {
            totalPackages = packagesCount;
            UpdatePackages();
        }
        
        public void SubscribeToPackageEvent(Package package)
        {
            package.Collected += AddPackage;
        }
        
        public void SubscribeToWeaponEvent(Weapon weapon)
        {
            weapon.onUpdateAmmo += UpdateAmmo;
            weapon.onSecondaryMagUpdated += UpdateAmmoMag;
            weapon.Shot += UpdateShotCooldown;
            shootingCooldownTimer = weapon.shootingCooldown;
        }
        #endregion
        #region Private Methods
        
        private void UpdateTimer(float currentTime)
        {
            currentTime += 1;
            
            float minutes = Mathf.FloorToInt(currentTime / 60);
            float seconds = Mathf.FloorToInt(currentTime % 60);
            
            hud.timerText.text = $"{minutes:00}:{seconds:00}";
        }
        
        private void UpdatePackages()
        {           
            hud.collectedPackagesText.text = $"{currentCollectedPackages}/{totalPackages}";
        }

        private void AddPackage()
        {
            currentCollectedPackages++;
            UpdatePackages();

            if (currentCollectedPackages == totalPackages)
            {
                UpdateExitPrompt();
            }
        }
        
        private void UpdateAmmo(int currentAmmo, int magSize)
        {
            hud.ammoText.text = $"{currentAmmo}/{magSize}";
        }

        private void UpdateShotCooldown(Weapon weapon)
        {
            shootingCDTimeLeft = shootingCooldownTimer;
        }

        private void UpdateAmmoMag(bool playerHasSecondaryMag)
        {
            hud.ammoMagImage.enabled = playerHasSecondaryMag;
        }

        private void UpdateExitPrompt()
        {
            hud.exitPromptText.enabled = true;
            StartCoroutine(FlashUIElement(hud.exitPromptText, 15, 2, 1));
        }

        private IEnumerator FlashUIElement(MaskableGraphic uiElement, float time, float stayOnTime, float stayOffTime)
        {
            float currentTime = 0;
            
            while (currentTime < time)
            {
                switch(uiElement.color.a)
                {
                    case 0:
                        uiElement.color = new Color(uiElement.color.r, uiElement.color.g, uiElement.color.b, 1);
                        currentTime += stayOnTime;
                        yield return new WaitForSeconds(stayOnTime);
                        break;
                    case 1:
                        uiElement.color = new Color(uiElement.color.r, uiElement.color.g, uiElement.color.b, 0);
                        currentTime += stayOffTime;
                        yield return new WaitForSeconds(stayOffTime);
                        break;
                }
            }

            uiElement.enabled = false;
        }
        #endregion
    }
}