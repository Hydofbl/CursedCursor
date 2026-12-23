using System;
using UnityEngine;

public class GameEventsManager : MonoBehaviour
{
    public static GameEventsManager instance { get; private set; }

    private void Awake()
    {
        if
            (instance != null)
        {
            Debug.LogError("Found more than one Game Events Manager in the scene.");
        }
        instance = this;

        Time.timeScale = 1.0f;
    }

    public event Action onReadMeOpened;

    public void ReadMeOpened()
    {
        if (onReadMeOpened != null)
        {
            onReadMeOpened();
        }

    }

    public void Quit()
    {
        Application.Quit();
    }

}
