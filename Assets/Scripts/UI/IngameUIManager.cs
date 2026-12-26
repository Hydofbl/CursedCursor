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
    [Tooltip("Red edges of the room")]
    [SerializeField] private Image damageOverlay;
    [Tooltip("Seconds and strength of the red edge after a hit")] [SerializeField] private float edgeTime = .25f;
    [SerializeField] private float edgeAlpha = .5f;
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
    // The bar at the bottom. Its parts stand still: nothing in it grows with an upgrade.
    internal const float BarHeight = 88f, WellHeight = 72f, NameY = 18f, StateY = -17f, NameSize = 24f, Gap = 8f;
    // Left ends and widths on the 1920 wide canvas. The coins hang on the right side of a wider one.
    private const float Left = 8f, HealthWidth = 372f, BarX = 70f, BarWidth = 280f, BarY = -15f;
    internal const float CoinWidth = 228f;
    // Blocks of the drawing are 32 high, the green part is 24.
    private const float BlockScale = 32f / 24f;
    private RectTransform _healthGroup, _healthWell, _coinGroup;
    private float CoinX => _canvas.rect.width - CoinWidth * .5f - Gap;
    private TMP_Text _healthName;
    internal Transform BarRoot => coinText.transform.parent.parent;
    internal Transform Canvas => coinText.canvas.rootCanvas.transform;
    // Regular cut. Titles go through UiKit.Title, which takes the bold one.
    internal TMP_FontAsset HudFont => UiKit.Body(enemyText.font);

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
            _barFrame = (RectTransform)healthBar.transform.parent;
            BuildBar();
            _coinItem = Juice.Add(coinText.transform, 0f, 0f);
            _enemyItem = Juice.Add(enemyText.transform, 0f, 0f);
            _healthItem = Juice.Add(healthText.transform, 0f, 0f);
            // What the last hit took stays white for a moment.
            _ghost = Instantiate(healthBar, healthBar.transform.parent);
            _ghost.name = "Lost health";
            _ghost.color = Color.white;
            _ghost.transform.SetSiblingIndex(healthBar.transform.GetSiblingIndex());
            MakeBlocks();
            Localization.LanguageChanged += Relabel;
        }
    }

    private void OnDestroy() => Localization.LanguageChanged -= Relabel;

    private void BuildBar()
    {
        var font = enemyText.font;
        // Same scaling as the HUD above it, so both keep one ruler on wide screens.
        coinText.GetComponentInParent<CanvasScaler>(true).screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var coins = (RectTransform)coinText.transform.parent;
        var bar = (RectTransform)coins.parent;
        bar.sizeDelta = new Vector2(bar.sizeDelta.x, BarHeight);
        if (bar.TryGetComponent<Image>(out var old)) old.enabled = false;
        BarBody.Attach(bar);

        _healthGroup = (RectTransform)_barFrame.parent;
        _healthGroup.anchoredPosition = new Vector2(Left, 0f);
        if (_healthGroup.Find("Start") is { } start) start.gameObject.SetActive(false);
        _healthGroup.sizeDelta = new Vector2(HealthWidth, WellHeight);
        // A dark screen let into the bar, round at its end like the button that used to be here.
        _healthWell = UiKit.Part(_healthGroup, "Well", 0, 0, HealthWidth, WellHeight, "bar_health", true).rectTransform;
        _healthWell.SetAsFirstSibling();
        if (_healthGroup.Find("Icon") is RectTransform heart)
        {
            heart.anchoredPosition = new Vector2(36f, 0f);
            heart.sizeDelta = new Vector2(60f, 60f);
            if (VirusArt.Get("heart") is { } drawn && heart.TryGetComponent<Image>(out var face))
            {
                face.sprite = drawn;
                face.preserveAspect = true;
            }
        }
        _healthName = UiKit.Title(_healthGroup, font, "", 0, 0, 140, 28, NameSize, Color.white, TextAlignmentOptions.Left);
        var name = _healthName.rectTransform;
        name.anchorMin = name.anchorMax = name.pivot = new Vector2(0f, .5f);
        name.anchoredPosition = new Vector2(BarX, NameY);
        _barFrame.anchoredPosition = new Vector2(BarX, BarY);
        _barFrame.sizeDelta = new Vector2(BarWidth, 26f);
        if (_barFrame.Find("Empty") is RectTransform empty)
        {
            empty.sizeDelta = new Vector2(BarWidth - 4f, 22f);
            // Dark like the bar of a boss, so white only ever means: this has just been lost.
            if (empty.TryGetComponent<Image>(out var back)) back.color = new Color32(42, 24, 66, 255);
        }
        healthBar.pixelsPerUnitMultiplier = BlockScale;
        Number(healthText, 32f, 190f);
        healthText.rectTransform.anchorMin = healthText.rectTransform.anchorMax = new Vector2(0f, .5f);
        healthText.rectTransform.anchoredPosition = new Vector2(BarX + BarWidth, NameY);

        // The place of the old clock.
        if (coins.TryGetComponent<Image>(out var plate)) plate.enabled = false;
        _coinGroup = coins;
        coins.sizeDelta = new Vector2(CoinWidth + Gap * 2f, BarHeight);
        if (coins.TryGetComponent<LayoutGroup>(out var layout)) layout.enabled = false;
        foreach (Transform child in coins) if (child != coinText.transform) child.gameObject.SetActive(false);
        UiKit.Part(coins, "Well", 0, 0, CoinWidth, WellHeight, "bar_tray").transform.SetAsFirstSibling();
        UiKit.Picture(coins, "Coin", -80, 0, 52, 52, VirusArt.Get("shop_coin"));
        Number(coinText, 36f, 152f);
        coinText.rectTransform.anchorMin = coinText.rectTransform.anchorMax = new Vector2(.5f, .5f);
        coinText.rectTransform.anchoredPosition = new Vector2(106f, 0f);
        _coinY = coins.anchoredPosition.y;
        Relabel();
    }

    // The label is set in the bold cut already.
    private static void Number(TMP_Text label, float size, float width)
    {
        label.fontStyle = FontStyles.Normal;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Right;
        label.fontSize = size;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.rectTransform.pivot = new Vector2(1f, .5f);
        label.rectTransform.sizeDelta = new Vector2(width, 44f);
        UiKit.Fit(label, 22f);
    }

    private void Relabel() => _healthName.text = Localization.Get("hud.health");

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

    // The river has run into the counter: one weight at the end.
    internal void Poured() => StartCoroutine(Weight());

    private IEnumerator Weight()
    {
        yield return new WaitForSecondsRealtime(.25f);
        _coinItem.Punch(punch * 1.6f);
        BarBody.Hit(CoinX, 12f);
        Sfx.Play(Sound.Thud, .45f, .8f, 0f, true);
    }

    public void CoinLanded(int amount)
    {
        if (amount <= 0) return;
        SetCoinAmount(_coin + amount);
        _coinRun = Time.unscaledTime - _coinAt < 1f ? Mathf.Min(_coinRun + 1, 5) : 0;
        _coinAt = Time.unscaledTime;
        BarBody.Hit(CoinX, 4f);
        Sfx.Play(Sound.Tick, .2f, 1.6f * Mathf.Pow(1.1225f, _coinRun), 0f, true);
    }

    // It was the last health. The bar gives way and the zero stays for a moment before the restore point works.
    private float _zeroUntil;
    internal void Zero()
    {
        _zeroUntil = Time.unscaledTime + .4f;
        BarBody.Hit(200f, 40f);
    }

    public void SetHealth(int health, int maxHealth)
    {
        _shownHealth = health;
        _maxHealth = maxHealth;
        bool isLow = health <= lowHealth;

        healthText.text = health + " / " + maxHealth;
        healthBar.color = isLow ? lowHealthColor : _healthBarColor;
        bool first = _health < 0f;
        float now = (float)health / maxHealth;
        // The blow lands where the green part ends. The last one breaks the whole bar in the middle.
        if (!first && now < _health) { if (health > 0) BarBody.Hit(200f, 11f); else BarBody.Hit(_canvas.rect.width * .5f, 40f); }
        _health = now;
        _hurtAt = Time.unscaledTime;
        if (!first) return;
        _bar.Value = _lost.Value = _health;
        ShowBar(healthBar, _health);
        ShowBar(_ghost, _health);
    }

    private void Update()
    {
        if (_health < 0f) return;
        // Whoever ended the run, the bar never shows health beside the window of a loss.
        if (_shownHealth > 0 && GameManager.Instance && GameManager.Instance.CurrentState == GameState.GameOver) SetHealth(0, _maxHealth);
        float dt = Time.unscaledDeltaTime;
        // Everything rides on the bar. The number keeps its height, it has to be read right now.
        BarBody.Sag = _health < .25f && _shownHealth > 0 ? 3f : 0f;
        float low = BarBody.At(200f);
        _healthGroup.anchoredPosition = new Vector2(Left, -low);
        healthText.rectTransform.anchoredPosition = new Vector2(BarX + BarWidth, NameY + low);
        if (_coinGroup) _coinGroup.anchoredPosition = new Vector2(_coinGroup.anchoredPosition.x, _coinY - BarBody.At(CoinX));
        if (_zeroUntil > 0f)
        {
            bool zero = Time.unscaledTime < _zeroUntil;
            healthText.text = (zero ? 0 : _shownHealth) + " / " + _maxHealth;
            if (!zero) { _zeroUntil = 0f; BarBody.Hit(200f, -9f); }
        }
        // New health waits for the blocks that bring it.
        float goal = Time.unscaledTime < _riseAt ? Mathf.Min(_health, _bar.Value) : _health;
        ShowBar(healthBar, _bar.Step(goal, 5f, .6f, dt));
        if (Time.unscaledTime > _hurtAt + ghostDelay || _lost.Value < goal) _lost.Step(goal, 2f, 1f, dt);
        ShowBar(_ghost, Mathf.Max(_lost.Value, _bar.Value));
        // The number beats like a heart, twice as often when health is low.
        float every = healthBar.color == lowHealthColor ? 1f : 2f, now = Mathf.Repeat(Juice.Beat, every);
        if (now < _lastBeat) _healthItem.Punch(every > 1f ? .8f : 1.8f);
        _lastBeat = now;
        MoveBlocks(dt);
    }

    // ------------------------------------------------ health in blocks of five, falling out of the bar or flying into it

    private struct Block
    {
        public RectTransform Body;
        public Vector2 From, Speed;
        public float Age, Spin;
        public bool Live, Home;
    }

    private const int HealthPerBlock = 5;
    private const float BlockFlight = .5f;
    private readonly Block[] _blocks = new Block[16];
    private int _nextBlock;
    private float _riseAt;
    private RectTransform _canvas, _blockRoot;

    private void MakeBlocks()
    {
        _canvas = (RectTransform)coinText.GetComponentInParent<CanvasScaler>(true).transform;
        var drawn = VirusArt.Get("hp_block");
        // Behind the number, but in front of the bar. Its corner is the corner of the screen.
        _blockRoot = UiKit.Box(_healthGroup, "Blocks", 0, 0, 0, 0, Color.clear);
        _blockRoot.SetSiblingIndex(healthText.transform.parent == _healthGroup ? healthText.transform.GetSiblingIndex() : 1);
        for (int i = 0; i < _blocks.Length; i++)
        {
            var body = UiKit.Box(_blockRoot, "Health block", 0, 0, drawn ? 26 : 16, drawn ? 26 : 30, drawn ? Color.white : _healthBarColor);
            body.anchorMin = body.anchorMax = Vector2.zero;
            var face = body.GetComponent<Image>();
            face.sprite = drawn ? drawn : healthBar.sprite;
            body.gameObject.SetActive(false);
            _blocks[i] = new Block { Body = body };
        }
    }

    // Where the green part ends right now, from the lower left corner of the canvas
    private Vector2 GreenEnd => new(Left + BarX + BarWidth * Mathf.Clamp01(_bar.Value), BarHeight * .5f + BarY);

    private void Launch(Vector2 from, Vector2 speed, float wait, bool home)
    {
        ref var block = ref _blocks[_nextBlock];
        _nextBlock = (_nextBlock + 1) % _blocks.Length;
        block.From = from;
        block.Speed = speed;
        block.Age = -wait;
        block.Spin = Random.Range(-3, 4) * 90f;
        block.Home = home;
        block.Live = true;
        block.Body.gameObject.SetActive(false);
        block.Body.SetAsLastSibling();
    }

    // The blocks a hit took jump out of the bar and drop off the screen.
    internal void Spill(int amount)
    {
        if (amount <= 0 || Juice.Motion <= 0f) return;
        int count = Mathf.Min(8, Mathf.CeilToInt(amount / (float)HealthPerBlock));
        Vector2 end = GreenEnd;
        for (int i = 0; i < count; i++)
            Launch(end + Vector2.left * (i * 12f + 6f), new Vector2(Random.Range(-60f, 200f), Random.Range(420f, 620f)), i * .02f, false);
    }

    // Green blocks fly from a place in the room into the bar.
    internal void Refill(Vector2 world, int amount)
    {
        var camera = Camera.main;
        if (amount <= 0 || Juice.Motion <= 0f || !camera) return;
        Vector2 from = camera.WorldToScreenPoint(world) * (_canvas.rect.width / Screen.width);
        int count = Mathf.Min(8, Mathf.CeilToInt(amount / (float)HealthPerBlock));
        for (int i = 0; i < count; i++) Launch(from, new Vector2((i - (count - 1) * .5f) * 36f, 90f), i * .05f, true);
        _riseAt = Time.unscaledTime + BlockFlight;
    }

    private void MoveBlocks(float dt)
    {
        _blockRoot.position = _canvas.TransformPoint(_canvas.rect.min);
        for (int i = 0; i < _blocks.Length; i++)
        {
            ref var block = ref _blocks[i];
            if (!block.Live) continue;
            block.Age += dt;
            if (block.Age < 0f) continue;
            if (!block.Body.gameObject.activeSelf) block.Body.gameObject.SetActive(true);
            Vector2 at;
            bool over;
            if (block.Home)
            {
                // Pops out of the ground, hangs, then is pulled in.
                float t = Mathf.Clamp01(block.Age / BlockFlight), pop = 1f - (1f - t) * (1f - t), pull = t * t * t;
                at = Vector2.Lerp(block.From + block.Speed * pop, GreenEnd, pull);
                over = t >= 1f;
            }
            else
            {
                at = block.From + block.Speed * block.Age + Vector2.down * (900f * block.Age * block.Age);
                over = at.y < -30f;
            }
            block.Body.anchoredPosition = at;
            // Turns in jerks, like everything that breaks on this computer.
            block.Body.localRotation = Quaternion.Euler(0f, 0f, block.Home ? 0f : Mathf.Round(block.Spin * block.Age / 30f) * 30f);
            if (!over) continue;
            block.Live = false;
            block.Body.gameObject.SetActive(false);
            if (!block.Home) continue;
            _healthItem.Punch(2.5f);
            Sfx.Play(Sound.Tick, .2f, 1.8f, 0f, true);
        }
    }

    private float _lastBeat, _coinY;
    private int _shownHealth, _maxHealth;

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
        // On the edges of the whole screen: the room now goes on into the dark beside it.
        var area = damageOverlay.rectTransform;
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;
        damageOverlay.enabled = true;

        for (float time = 0f; time < edgeTime; time += Time.unscaledDeltaTime)
        {
            float left = 1f - time / edgeTime;
            damageOverlay.color = new Color(1f, 1f, 1f, left * left * edgeAlpha);
            yield return null;
        }

        damageOverlay.enabled = false;
    }
}
