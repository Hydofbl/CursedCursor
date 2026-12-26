using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Define the different states of the game
public enum GameState
{
    Gameplay,
    Paused,
    GameOver,
    LevelEnd
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Store the current state of the game
    public GameState CurrentState;
    // Store the previous state of the game
    public GameState PreviousState;

    [Header("Screens")]
    public GameObject PauseScreen;
    public GameObject ResultScreen;
    public GameObject GameOverScreen;

    [Tooltip("Seconds between the last hit and the game over screen. The result waits for Fight.VictoryAt")]
    [SerializeField] private float screenDelay = 0.7f;

    // Flags to check if the game is over or the level end
    public bool IsGameOver = false;
    public bool IsLevelEnd = false;

    // Time must not continue after a hit stop
    public bool IsFrozen { get; private set; }

    private int _startCoin;

#if UNITY_WEBGL && !UNITY_EDITOR
    private int _screenWidth;
#endif

    public int EarnedCoin => GameDataManager.Instance.GetCoin() - _startCoin;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            Debug.LogWarning("EXTRA " + this + " DELETED.");
        }
        else
        {
            Instance = this;
        }

        // Exists already when coming from the main menu, missing when a level is played directly in the editor
        if (GameDataManager.Instance == null)
        {
            new GameObject(nameof(GameDataManager)).AddComponent<GameDataManager>();
        }

        // If game stopped, continue game
        Time.timeScale = 1f;
        
    }

    private void Start()
    {
        SetInGameDatas();
        RunProgress.BeginLevel();
        PermissionPanel.Attach();
        RunHud.Attach();
        RunWindow.Attach();
        VirusDirector.Attach();
        ArenaAds.Attach();
        WallAnswer.Attach();
    }

    private void Update()
    {
        switch (CurrentState)
        {
            case GameState.Gameplay:
                // Gameplay State Codes
                CheckForPauseAndResume();
                break;

            case GameState.Paused:
                // Pause State Codes
                CheckForPauseAndResume();
                break;

            case GameState.LevelEnd:
                if (!IsLevelEnd)
                {
                    IsLevelEnd = true;
                    Debug.Log("Level Done");

                    // Build index of a level scene is its level number
                    int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
                    GameDataManager.Instance.SaveNextLevel(Mathf.Max(GameDataManager.Instance.GetLevel(), nextLevel));

                    StartCoroutine(ShowScreen(ResultScreen));
                }
                break;
            case GameState.GameOver:
                // GameOver State Codes
                if (!IsGameOver)
                {
                    IsGameOver = true;
                    FreezeTime();
                    Debug.Log("Game is Over");

                    RunProgress.Lose(EarnedCoin);

                    StartCoroutine(ShowScreen(GameOverScreen));
                }
                break;
            default:
                Debug.LogWarning("STATE DOES NOT EXIST.");
                break;
        }
    }

    public void ChangeState(GameState state)
    {
        CurrentState = state;
    }

    public void PauseGame()
    {
        if (!RunProgress.Choosing && CurrentState == GameState.Gameplay)
        {
            PreviousState = CurrentState;
            ChangeState(GameState.Paused);
            FreezeTime();
            PauseScreen.SetActive(true);
            Debug.Log("Game is paused");
            Cursor.visible = true;
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            ChangeState(PreviousState);
            Time.timeScale = 1f;
            IsFrozen = false;
            PauseScreen.SetActive(false);
            Debug.Log("Game is resumed");
            Cursor.visible = false;
        }
    }

    // Runs in the background as well, because a browser would show a black picture after a size change otherwise
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !QuickTest.Driven && CurrentState == GameState.Gameplay)
        {
            PauseGame();
        }
    }

    void CheckForPauseAndResume()
    {
        if (RunProgress.Choosing) return;
#if UNITY_WEBGL && !UNITY_EDITOR
        // The browser keeps the Escape key for leaving full screen, so the size change pauses the game
        bool isResized = _screenWidth != 0 && _screenWidth != Screen.width;
        _screenWidth = Screen.width;

        if (isResized)
        {
            PauseGame();
            return;
        }
#endif

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void FreezeTime()
    {
        IsFrozen = true;
        Time.timeScale = 0f;
    }

    internal void ChoosePermission(bool choosing)
    {
        if (choosing) FreezeTime();
        else if (CurrentState == GameState.Gameplay)
        {
            IsFrozen = false;
            Time.timeScale = 1f;
        }
        Cursor.visible = choosing;
    }

    // Lets the last effect finish before covering the screen
    private IEnumerator ShowScreen(GameObject screen)
    {
        yield return new WaitForSecondsRealtime(IsLevelEnd ? VirusTuning.I.Fight.VictoryAt : screenDelay);

        FreezeTime();
        screen.SetActive(true);
        LevelAudio.Instance.PlayResult(IsLevelEnd);
        Cursor.visible = true;
    }

    void SetInGameDatas()
    {
        GameDataManager.Instance.LoadDatas();
        _startCoin = GameDataManager.Instance.GetCoin();

        IngameUIManager.Instance.SetCoinAmount(_startCoin);
    }
}
