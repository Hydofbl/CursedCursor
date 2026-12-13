using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngameUIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text totalEnemyText;
    [SerializeField] private TMP_Text currentEnemyText;
    [SerializeField] private TMP_Text healthText;

    [Header("Reactions")]
    [Tooltip("Red edges of the screen")]
    [SerializeField] private Image damageOverlay;
    [SerializeField] private float damageTime = 0.4f;
    [SerializeField] private float punchTime = 0.2f;
    [SerializeField] private float punchScale = 0.18f;
    [SerializeField] private int lowHealth = 30;
    [SerializeField] private Color lowHealthColor = new Color(0.75f, 0.05f, 0.1f);

    private Color _healthColor;
    private int _coin = -1;

    public static IngameUIManager Instance;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            _healthColor = healthText.color;
        }
    }

    public void SetTotalEnemy(int count)
    {
        totalEnemyText.text = count.ToString();
    }

    public void SetCurrentEnemy(int count)
    {
        currentEnemyText.text = count.ToString();
    }

    public void SetCoinAmount(int amount)
    {
        coinText.text = amount.ToString();

        if (_coin >= 0 && amount > _coin)
        {
            StartCoroutine(Punch(coinText.transform));
        }

        _coin = amount;
    }

    public void SetHealth(int health)
    {
        healthText.text = health.ToString();
        healthText.color = health <= lowHealth ? lowHealthColor : _healthColor;
    }

    public void ShowDamage()
    {
        StartCoroutine(Punch(healthText.transform));
        StartCoroutine(FadeDamageOverlay());
    }

    private IEnumerator Punch(Transform target)
    {
        for (float time = 0f; time < punchTime; time += Time.unscaledDeltaTime)
        {
            float left = 1f - time / punchTime;
            target.localScale = Vector3.one * (1f + punchScale * left * left);
            yield return null;
        }

        target.localScale = Vector3.one;
    }

    private IEnumerator FadeDamageOverlay()
    {
        damageOverlay.enabled = true;

        for (float time = 0f; time < damageTime; time += Time.unscaledDeltaTime)
        {
            float left = 1f - time / damageTime;
            damageOverlay.color = new Color(1f, 1f, 1f, left * left);
            yield return null;
        }

        damageOverlay.enabled = false;
    }
}
