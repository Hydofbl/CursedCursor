using TMPro;
using UnityEngine;

public class ResultWindow : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;

    private void OnEnable()
    {
        messageText.text = Localization.Format("result.message", GameManager.Instance.EarnedCoin);
    }
}
