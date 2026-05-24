using UnityEngine;

namespace SharedInLevels
{
    public class SpawnPoint : MonoBehaviour
    {
        protected LevelManager levelManager;

        void Awake()
        {
            levelManager = LevelManager.instance;
        }
    }
}
