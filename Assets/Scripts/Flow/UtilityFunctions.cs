using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace Flow
{
    public static class UtilityFunctions
    {
        public static bool skipStartScene = false;
        public static void Quit()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
        }

        public static void LoadLevel(string containerScenePath, string levelScenePath)
        {
            SceneManager.LoadScene(containerScenePath);
            SceneManager.LoadScene(levelScenePath, LoadSceneMode.Additive);
            Cursor.visible = false;
        }

        public static void LoadMainLevel()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("Scenes/Gameplay/Containers/Container");
            SceneManager.LoadScene("Scenes/Gameplay/LevelDesign/LevelComplete", LoadSceneMode.Additive);
            Cursor.visible = false;
        }

        public static void LoadMenu()
        {
            Time.timeScale = 1;
            Cursor.visible = true;
            SceneManager.LoadScene("Scenes/Menu/Main Menu");
            skipStartScene = false;
        }
    }
}
