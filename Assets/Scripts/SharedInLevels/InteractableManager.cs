using Objects;
using System.Collections.Generic;
using UnityEngine;

namespace SharedInLevels
{
    public class InteractableManager : MonoBehaviour
    {
        private LevelManager levelManager;

        public List<Transform> packageSpawnPoints = new List<Transform>();
        public List<Transform> ammoSpawnPoints = new List<Transform>();
        public Door exitPoint;

        void Awake()
        {
            levelManager = LevelManager.instance;
        }

        void Start()
        {
            levelManager.SpawnPackagesAndLinkToDoorAndHUD(packageSpawnPoints, exitPoint);
            levelManager.SpawnAmmos(ammoSpawnPoints);
        }
    }
}
