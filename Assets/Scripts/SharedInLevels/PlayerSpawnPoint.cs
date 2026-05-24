namespace SharedInLevels
{
    public class PlayerSpawnPoint : SpawnPoint
    {
        void Start()
        {
            levelManager.playerSpawnPoint = transform;
            levelManager.SpawnPlayer();
        }
    }
}
