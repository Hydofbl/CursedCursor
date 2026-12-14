using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AppQuit : MonoBehaviour
{
    private IEnumerator ApplicationQuit()
    {
        yield return new WaitForSeconds(2f);

#if UNITY_WEBGL && !UNITY_EDITOR
        // A browser tab cannot be closed by the game and Application.Quit would leave a frozen picture,
        // so the computer restarts instead
        GameDataManager.ResetProgress();
        SceneManager.LoadScene(0);
#else
        Application.Quit();
#endif
    }

    public void QuitCoroutine()
    {
        StartCoroutine(ApplicationQuit());
    }
}
