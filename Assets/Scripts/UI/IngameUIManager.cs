using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngameUIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text enemyText;
    [SerializeField] private TMP_Text healthText;
    [Tooltip("Gets as wide as the remaining part of the health")]
    [SerializeField] private Image healthBar;

    [Header("Reactions")]
    [Tooltip("Red edges of the screen")]
    [SerializeField] private Image damageOverlay;
    [SerializeField] private float damageTime = 0.4f;
    [SerializeField] private float punchTime = 0.2f;
    [SerializeField] private float punchScale = 0.18f;
    [SerializeField] private int lowHealth = 30;
    [SerializeField] private Color lowHealthColor = new Color(0.75f, 0.05f, 0.1f);

    private Color _healthColor;
    private Color _healthBarColor;
    private int _coin = -1;
    private int _totalEnemy;
    private int _currentEnemy;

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
            _healthBarColor = healthBar.color;
        }
    }

    public void SetTotalEnemy(int count)
    {
        _totalEnemy = count;
        RefreshEnemyText();
    }

    public void SetCurrentEnemy(int count)
    {
        _currentEnemy = count;
        RefreshEnemyText();
    }

    private void RefreshEnemyText()
    {
        enemyText.text = $"{_currentEnemy}/{_totalEnemy}";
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

    public void SetHealth(int health, int maxHealth)
    {
        bool isLow = health <= lowHealth;

        healthText.text = $"{health}/{maxHealth}";
        healthText.color = isLow ? lowHealthColor : _healthColor;
        healthBar.color = isLow ? lowHealthColor : _healthBarColor;
        healthBar.rectTransform.anchorMax = new Vector2((float)health / maxHealth, 1f);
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
