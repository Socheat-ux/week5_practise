using UnityEngine;
using UnityEngine.SceneManagement;

// Put one in every scene and hook buttons to its public methods.
// Scene names must match the files in Assets/Scenes and be added to Build Settings.
public class SceneController : MonoBehaviour
{
    public const string MenuScene     = "MenuScene";
    public const string GameScene     = "GameScene";
    public const string GameOverScene = "GameOverScene";

    public void LoadMenu()     => Load(MenuScene);
    public void LoadGame()     => Load(GameScene);   // Play / Restart buttons
    public void LoadGameOver() => Load(GameOverScene);

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
