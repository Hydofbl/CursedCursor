using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public static ScenesManager Instance;

    public const int LevelCount = 4;

    void Awake()
    {
        Instance = this;
    }

    public enum Scene
    {
        MainMenuScene,
        Level1,
        Level2,
        Level3,
        Level4
    }

    public void LoadScene(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }

    public void LoadScene(string sceneName) 
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSavedLevel()
    {
        int level = Mathf.Clamp(GameDataManager.Instance.GetLevel(), 1, LevelCount);
        var desktop = FindFirstObjectByType<RecoveryDesktop>();
        if (desktop) desktop.Enter(level);
        else Portal.Enter(level);
    }

    public void ReloadScene()
    {
        if (RunProgress.LastLoss)
        {
            LoadMainMenu();
            return;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        // Coins earned so far are kept, exactly like after a loss.
        GameDataManager.Instance.Save();
        Portal.Return();
    }
}
