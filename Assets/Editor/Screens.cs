using UnityEngine;

// Opens the screens of the game for a picture, without playing up to them.
public static class Screens
{
    public static void Pause() => GameManager.Instance.PauseGame();
    public static void Resume() => GameManager.Instance.ResumeGame();
    public static void Cards() => RunProgress.OfferCards(() => { });
    public static void Skip() => RunProgress.Choose(null);
    public static void Die() => CursorManager.Instance.TakeDamage(9999, "by.bullet");
    public static void Hands() => RunProgress.Grant(RunProgress.Permission.Drag, RunProgress.Permission.Copy, RunProgress.Permission.Zip, RunProgress.Permission.Track);
    public static void Kill() { foreach (var boss in Object.FindObjectsByType<BossEnemy>(FindObjectsSortMode.None)) boss.GetHit(99999); }
    public static void Four()
    {
        Cards();
        foreach (RunProgress.Permission card in System.Enum.GetValues(typeof(RunProgress.Permission)))
            if (RunProgress.Offer.Count < 4 && !RunProgress.Offer.Contains(card)) RunProgress.Offer.Add(card);
        PermissionPanel.Close();
        PermissionPanel.Open();
    }
    public static void Press(string number)
    {
        var modal = GameObject.Find("Permissions").transform;
        modal.Find(RunProgress.Offer[int.Parse(number) - 1].ToString()).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    }
    public static void Look(string number) => UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(
        GameObject.Find("Permissions").transform.Find(RunProgress.Offer[int.Parse(number) - 1].ToString()).gameObject);
}
