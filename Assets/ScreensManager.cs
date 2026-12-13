using UnityEngine;

public class ScreensManager : MonoBehaviour
{
    [SerializeField] GameObject firstScene;
    [SerializeField] GameObject secondScene;
    [SerializeField] GameObject thirdScene;
    [SerializeField] GameObject fourthScene;
    [SerializeField] GameObject intro;

    void Start()
    {
        GameDataManager.Instance.LoadDatas();
        int level = GameDataManager.Instance.GetLevel();

        firstScene.SetActive(level <= 1);
        secondScene.SetActive(level == 2);
        // Level 4 is started from the third desktop, the last desktop is the ending
        thirdScene.SetActive(level == 3 || level == 4);
        fourthScene.SetActive(level > 4);

        if (level > 1 || PlayerPrefs.HasKey("isIntroPlayed"))
        {
            intro.SetActive(false);
        }
    }
}
