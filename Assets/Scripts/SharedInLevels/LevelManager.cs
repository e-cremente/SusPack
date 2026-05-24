using System.Collections.Generic;
using UnityEngine;
using PlayerAssembly;
using InputAssembly;
using Flow;
using Objects;
using HUDSystem;
using InteractionSystem;

namespace SharedInLevels
{
    public class LevelManager : MonoBehaviour
    {
        public delegate void SpawnEvent();
        
        public event SpawnEvent onSpawn;
        
        //  Player data section
        
        //  Player
        [SerializeField]
        private Player playerPrefab;
        private Player playerInstance;
        private Transform _playerSpawnPoint;
        
        public Transform playerSpawnPoint
        {
            get { return _playerSpawnPoint; }
            set { _playerSpawnPoint = value; }
        }
        
        //  Player controller
        [SerializeField]
        private PlayerController playerController;
        private PlayerController playerControllerInstance;
        
        //  Input
        [SerializeField]
        private InputManager inputManagerPrefab;
        private InputManager inputManagerInstance;
        public InputManager inputProperty { get { return inputManagerInstance; } }

        //  Camera
        [SerializeField]
        private FirstPersonCamera firstPersonCameraPrefab;
        private FirstPersonCamera firstPersonCameraInstance;
        
        public static LevelManager instance;
        
        //  UI data section
        [SerializeField]
        private UIController uiControllerPrefab;
        private UIController uiControllerInstance;
        
        [SerializeField]
        private PauseMenuManager pauseMenuPrefab;
        private PauseMenuManager pauseMenuInstance;
 
        public PauseMenuManager pauseProperty { get {  return pauseMenuInstance; } }
        
        //  HUD data section
        [SerializeField]
        private HUD hudPrefab;
        [HideInInspector]
        public HUD hudInstance;
        
        [SerializeField]
        private HUDManager hudManagerPrefab;
        private HUDManager hudManagerInstance;
        
        [SerializeField] 
        private WinningScreenManager winningScreenManagerPrefab;
        private WinningScreenManager winningScreenManagerInstance;
        
        [SerializeField] 
        private LosingScreenManager losingScreenManagerPrefab;
        private LosingScreenManager losingScreenManagerInstance;
        
        //  Package data section
        [SerializeField]
        private Package packagePrefab;
        private List<Package> packageInstances;
        
        //  Ammo data section
        [SerializeField]
        private Ammo ammoPrefab;
        private List<Ammo> ammoInstances;

        private StartScene startScene;

       // public static bool skipStartScene = false;

        void Awake()
        {
            instance = this;
            inputManagerInstance = Instantiate<InputManager>(inputManagerPrefab);
            playerControllerInstance = Instantiate<PlayerController>(playerController);
            pauseMenuInstance = Instantiate<PauseMenuManager>(pauseMenuPrefab);
            uiControllerInstance = Instantiate<UIController>(uiControllerPrefab);
            hudInstance = Instantiate<HUD>(hudPrefab);
            hudManagerInstance = Instantiate<HUDManager>(hudManagerPrefab);
            winningScreenManagerInstance = Instantiate<WinningScreenManager>(winningScreenManagerPrefab);
            losingScreenManagerInstance = Instantiate<LosingScreenManager>(losingScreenManagerPrefab);
            startScene = GetComponent<StartScene>();
        }
        
        void Start()
        {
            uiControllerInstance.LinkToPauseMenu(pauseMenuInstance, inputManagerInstance);
            hudManagerInstance.LinkToHUD(hudInstance);
            hudManagerInstance.TimerRanOff += OnTimerRanOff;
            losingScreenManagerInstance.LinkToInput(inputManagerInstance);
            winningScreenManagerInstance.LinkToInput(inputManagerInstance);
        }
        
        public void SpawnPlayer()
        {
            playerInstance = Instantiate<Player>(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);
            firstPersonCameraInstance = Instantiate<FirstPersonCamera>(firstPersonCameraPrefab, playerInstance.cameraOffset.position, playerInstance.transform.rotation, playerInstance.cameraOffset);
            firstPersonCameraInstance.cameraSettings = pauseMenuInstance.GetComponent<CameraSettings>();
            hudManagerInstance.SubscribeToWeaponEvent(playerInstance.weapon);
            hudManagerInstance.PlayerInteractionRef = playerInstance.GetComponent<PlayerInteraction>();
            playerControllerInstance.LinkToPlayer(playerInstance, inputManagerInstance, firstPersonCameraInstance);
            onSpawn?.Invoke();
        }
        
        public void SpawnPackage(Transform spawnPoint)
        {
            Package packageInstance = Instantiate<Package>(packagePrefab, spawnPoint.position, spawnPoint.rotation);
            packageInstances.Add(packageInstance);
            packageInstance.PackageSpawned += startScene.PlayAudioPackage;
        }
        
        public void SpawnPackagesAndLinkToDoorAndHUD(List<Transform> packageSpawnPoints, Door exitPoint)
        {
            for(int i = 0; i < packageSpawnPoints.Count; i++)
            {
                Package packageInstance = Instantiate<Package>(packagePrefab, packageSpawnPoints[i].position, packageSpawnPoints[i].rotation);
                hudManagerInstance.SubscribeToPackageEvent(packageInstance);
                exitPoint.SubscribeToPackageEvent(packageInstance);
            }
            hudManagerInstance.UpdatePackageCount(packageSpawnPoints.Count);
            exitPoint.Won += OnPlayerWon;
            exitPoint.UpdatePackageCount(packageSpawnPoints.Count);
        }
        
        public void SpawnAmmos(List<Transform> ammoSpawnPoints)
        {
            for (int i = 0; i < ammoSpawnPoints.Count; i++)
            {
                Ammo ammoInstance = Instantiate<Ammo>(ammoPrefab, ammoSpawnPoints[i].position, ammoSpawnPoints[i].rotation);
            }
        }
        
        public Player GetPlayer()
        {
            return playerInstance;
        }

        public void OnPlayerGotCaught()
        {
            OnPlayerLost();
            losingScreenManagerInstance.UpdateLossReason(timerRanOff:false);
        }
        
        private void OnTimerRanOff()
        {
            OnPlayerLost();
            losingScreenManagerInstance.UpdateLossReason(timerRanOff:true);
        }

        private void OnPlayerLost()
        {
            GameEnd();
            losingScreenManagerInstance.gameObject.SetActive(true);
        }
        
        private void OnPlayerWon()
        {
            GameEnd();
            winningScreenManagerInstance.gameObject.SetActive(true);
        }

        private void GameEnd()
        {
            Time.timeScale = 0;
            hudInstance.gameObject.SetActive(false);
            inputManagerInstance.playerControls = false;
        }
    }
}
