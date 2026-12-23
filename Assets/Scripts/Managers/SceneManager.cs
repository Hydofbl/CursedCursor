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
        LoadScene("Level" + level);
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
        var manager = GameManager.Instance;
        if (manager && manager.CurrentState == GameState.Paused)
            GameDataManager.Instance.SetCoin(GameDataManager.Instance.GetCoin() - manager.EarnedCoin);
        SceneManager.LoadScene(Scene.MainMenuScene.ToString());
    }
}
