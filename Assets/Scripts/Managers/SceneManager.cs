using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public static ScenesManager Instance;

    private const int LevelCount = 4;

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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        // The last level ends on the final desktop in the main menu
        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(Scene.MainMenuScene.ToString());
    }
}
