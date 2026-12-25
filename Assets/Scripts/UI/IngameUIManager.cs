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
    [Tooltip("How hard the numbers jump")]
    [SerializeField] private float punch = 5f;
    [Tooltip("Seconds before the white part of a hit follows the bar")]
    [SerializeField] private float ghostDelay = 0.35f;
    [SerializeField] private int lowHealth = 30;
    [SerializeField] private Color lowHealthColor = new Color(0.75f, 0.05f, 0.1f);

    private Color _healthBarColor;
    private int _coin = -1;
    private int _totalEnemy;
    private int _currentEnemy;
    private Juice.Item _coinItem, _enemyItem, _healthItem;
    private Image _ghost;
    private Spring _bar, _lost;
    private float _health = -1f, _hurtAt;

    public static IngameUIManager Instance;
    private RectTransform _barFrame;
    // Right end of the health bar on the 1920 wide canvas
    internal float BarEnd => 184f + _barFrame.sizeDelta.x;
    internal Transform Canvas => coinText.canvas.rootCanvas.transform;
    internal TMP_FontAsset HudFont => enemyText.font;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            _healthBarColor = healthBar.color;
            // The room shows its own enemies in the objective strip.
            enemyText.transform.parent.gameObject.SetActive(false);
            foreach (var label in coinText.transform.parent.GetComponentsInChildren<TMP_Text>(true)) label.color = UiKit.Dark;
            _barFrame = (RectTransform)healthBar.transform.parent;
            _barFrame.anchoredPosition = new Vector2(184f, 0f);
            _coinItem = Juice.Add(coinText.transform, 0f, 0f);
            _enemyItem = Juice.Add(enemyText.transform, 0f, 0f);
            _healthItem = Juice.Add(healthText.transform, 0f, 0f);
            // What the last hit took stays white for a moment.
            _ghost = Instantiate(healthBar, healthBar.transform.parent);
            _ghost.name = "Lost health";
            _ghost.color = Color.white;
            _ghost.transform.SetSiblingIndex(healthBar.transform.GetSiblingIndex());
        }
    }

    public void SetTotalEnemy(int count)
    {
        _totalEnemy = count;
        RefreshEnemyText();
    }

    public void SetCurrentEnemy(int count)
    {
        if (count < _currentEnemy) _enemyItem.Punch(punch);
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
            _coinItem.Punch(punch);
        }

        _coin = amount;
    }

    // Called when a flying coin reaches the taskbar
    private int _coinRun;
    private float _coinAt;

    public void CoinLanded(int amount)
    {
        if (amount <= 0) return;
        SetCoinAmount(_coin + amount);
        _coinRun = Time.unscaledTime - _coinAt < 1f ? Mathf.Min(_coinRun + 1, 5) : 0;
        _coinAt = Time.unscaledTime;
        Sfx.Play(Sound.Tick, .2f, 1.6f * Mathf.Pow(1.1225f, _coinRun), 0f, true);
    }

    public void SetHealth(int health, int maxHealth)
    {
        bool isLow = health <= lowHealth;

        healthText.text = health.ToString();
        healthBar.color = isLow ? lowHealthColor : _healthBarColor;
        // One block is five health, so the bar grows with every upgrade.
        float width = Mathf.Clamp(maxHealth * 2.2f, 110f, 440f);
        _barFrame.sizeDelta = new Vector2(width, _barFrame.sizeDelta.y);
        if (_barFrame.Find("Empty") is RectTransform empty) empty.sizeDelta = new Vector2(width - 4f, empty.sizeDelta.y);
        bool first = _health < 0f;
        _health = (float)health / maxHealth;
        _hurtAt = Time.unscaledTime;
        if (!first) return;
        _bar.Value = _lost.Value = _health;
        ShowBar(healthBar, _health);
        ShowBar(_ghost, _health);
    }

    private void Update()
    {
        if (_health < 0f) return;
        float dt = Time.unscaledDeltaTime;
        ShowBar(healthBar, _bar.Step(_health, 5f, .6f, dt));
        if (Time.unscaledTime > _hurtAt + ghostDelay || _lost.Value < _health) _lost.Step(_health, 2f, 1f, dt);
        ShowBar(_ghost, Mathf.Max(_lost.Value, _bar.Value));
        // The number beats like a heart, twice as often when health is low.
        float every = healthBar.color == lowHealthColor ? 1f : 2f, now = Mathf.Repeat(Juice.Beat, every);
        if (now < _lastBeat) _healthItem.Punch(every > 1f ? .8f : 1.8f);
        _lastBeat = now;
    }

    private float _lastBeat;

    private static void ShowBar(Image bar, float share)
    {
        var to = bar.rectTransform.anchorMax;
        to.x = Mathf.Clamp01(share);
        bar.rectTransform.anchorMax = to;
    }

    public void ShowDamage()
    {
        _healthItem.Punch(punch);
        StartCoroutine(FadeDamageOverlay());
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
