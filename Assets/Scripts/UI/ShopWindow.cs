using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The upgrade program. A row updates in its place: the money leaves the balance and lands in the new box.
public sealed class ShopWindow : MonoBehaviour
{
    private sealed class Row
    {
        public Upgrade Upgrade;
        public Image Back;
        public RectTransform Install;
        public GameObject Ring;
        public RectTransform Icon, ButtonBody;
        public Image[] Boxes;
        public Button Button;
        public Image Face, Coin;
        public TMP_Text About, Price, Done;
        public Spring Box, Hop;
        public float Bought = 9f, Refused = 9f;
        public int NewBox = -1;
        public Vector2 ButtonHome;
    }

    private static readonly Color32 Rim = UiKit.Edge, Full = new(146, 216, 37, 255), Ice = new(220, 235, 250, 255),
        Mint = new(186, 255, 226, 255), Grey = new(90, 90, 90, 255), Green = new(20, 111, 66, 255), Sun = new(240, 160, 40, 255);
    private static readonly string[] Icons = { "shop_damage", "shop_health", "shop_coin", "shop_reroll", "shop_restore", "shop_admin" };
    // How far an installer is at each tick. Nobody has ever seen one move evenly.
    internal static readonly float[] Jumps = { 0f, .41f, .86f, 1f };
    private const float W = 692f, H = 704f;

    private readonly List<Row> _rows = new();
    private readonly RectTransform[] _coins = new RectTransform[4];
    private RectTransform _balanceBody, _ghost;
    private TMP_Text _balance;
    private Image _balanceBack;
    private Spring _balanceHop;
    private Row _flying;
    private float _shown, _from, _ghostAge = 9f, _ghostReach;
    private Row _ghostTo;
    private TMP_FontAsset _font;

    // Called with the index of the upgrade after each purchase.
    internal Action<int> Bought;
    internal Action Refused;

    private static Vector2 In(float x, float y, float w, float h) => new(x + w / 2 - 1204 - W / 2, 56 + H / 2 - y - h / 2);

    internal void Build(TMP_FontAsset font)
    {
        _font = font;
        var data = Resources.Load<UpgradeData>("UpgradeData");
        _shown = GameDataManager.Instance.GetCoin();
        var at = In(1222, 124, 300, 66);
        _balanceBody = UiKit.Box(transform, "Balance", at.x, at.y, 300, 66, Color.clear);
        _balanceBack = UiKit.Round(_balanceBody, "Back", 0, 0, 300, 66, 8, Color.clear).GetComponent<Image>();
        UiKit.Picture(_balanceBody, "Coin", -112, 0, 56, 56, VirusArt.Get("shop_coin"));
        _balance = UiKit.Title(_balanceBody, font, "", 34, 0, 200, 56, 44, UiKit.Ink, TextAlignmentOptions.Left);
        if (RunProgress.LastLoss)
        {
            at = In(1528, 129, 344, 56);
            UiKit.Label(transform, font, Localization.Format("shop.lastRun", RunProgress.LastEarned), at.x, at.y, 344, 56, 28, UiKit.Ink, TextAlignmentOptions.Right);
        }
        for (int i = 0; i < data.Upgrades.Length; i++) Make(data.Upgrades[i], i);
        for (int i = 0; i < _coins.Length; i++)
        {
            _coins[i] = UiKit.Picture(transform, "Flying coin", 0, 0, 34, 34, VirusArt.Get("shop_coin")).rectTransform;
            _coins[i].gameObject.SetActive(false);
        }
        _ghost = UiKit.Picture(transform, "Dragged coin", 0, 0, 50, 50, VirusArt.Get("shop_coin")).rectTransform;
        _ghost.GetComponent<Image>().color = new Color(1f, 1f, 1f, .6f);
        _ghost.gameObject.SetActive(false);
        Paint();
    }

    private void Make(Upgrade upgrade, int index)
    {
        var row = new Row { Upgrade = upgrade };
        var at = In(1228, 205 + index * 90, 644, 84);
        var root = UiKit.Box(transform, "Row " + upgrade.Type, at.x, at.y, 644, 84, Color.clear);
        row.Ring = UiKit.Box(root, "Ring", 0, 0, 654, 94, UiKit.Ink).gameObject;
        UiKit.Box(row.Ring.transform, "Sun", 0, 0, 650, 90, Sun);
        UiKit.Box(root, "Rim", 0, 0, 644, 84, Rim);
        row.Back = UiKit.Box(root, "Back", 0, 0, 640, 80, Color.white).GetComponent<Image>();
        // The bought row installs itself: the bar jumps like every real one, and stops where they all stop.
        row.Install = UiKit.Box(root, "Install", -320, 0, 640, 80, Mint);
        row.Install.pivot = new Vector2(0f, .5f);
        row.Install.anchoredPosition = new Vector2(-320f, 0f);
        row.Install.gameObject.SetActive(false);
        Vector2 L(float x, float y, float w, float h) => new(x + w / 2 - 322, 42 - y - h / 2);
        var p = L(14, 10, 64, 64);
        row.Icon = UiKit.Picture(root, "Icon", p.x, p.y, 64, 64, VirusArt.Get(Icons[(int)upgrade.Type])).rectTransform;
        float room = 446f - (upgrade.MaxLevel - 1) * 26f - 96f;
        p = L(88, 8, room, 36);
        UiKit.Title(root, _font, Localization.Get(upgrade.TitleKey), p.x, p.y, room, 36, 28, UiKit.Ink, TextAlignmentOptions.Left);
        p = L(88, 44, 384, 32);
        row.About = UiKit.Label(root, _font, "", p.x, p.y, 384, 32, 24, UiKit.Ink, TextAlignmentOptions.Left);
        row.About.textWrappingMode = TextWrappingModes.NoWrap;
        UiKit.Fit(row.About, 18f);
        row.Boxes = new Image[upgrade.MaxLevel];
        for (int i = 0; i < upgrade.MaxLevel; i++)
        {
            p = L(446 - (upgrade.MaxLevel - 1 - i) * 26, 16, 20, 20);
            var rim = UiKit.Box(root, "Level", p.x, p.y, 20, 20, UiKit.Ink);
            row.Boxes[i] = UiKit.Box(rim, "Fill", 0, 0, 14, 14, Color.white).GetComponent<Image>();
        }
        p = L(478, 14, 154, 56);
        row.Button = UiKit.XpButton(root, _font, "Buy", p.x, p.y, 154, 56, "", 28);
        row.ButtonHome = p;
        row.ButtonBody = (RectTransform)row.Button.transform;
        row.Face = row.Button.GetComponent<Image>();
        row.Price = row.Button.GetComponentInChildren<TMP_Text>();
        row.Coin = UiKit.Picture(row.ButtonBody, "Coin", -48, 0, 30, 30, VirusArt.Get("shop_coin"));
        row.Done = UiKit.Title(root, _font, Localization.Get("shop.max_level"), p.x, p.y, 154, 60, 24, Green, TextAlignmentOptions.Center);
        row.Button.onClick.AddListener(() => Click(row));
        _rows.Add(row);
    }

    private void Paint()
    {
        int coins = GameDataManager.Instance.GetCoin();
        // With nothing in reach, the nearest goal gets the promise.
        Row goal = null;
        bool any = false;
        foreach (var row in _rows)
        {
            if (row.Upgrade.CurrentLevel >= row.Upgrade.MaxLevel) continue;
            int price = row.Upgrade.Prices[row.Upgrade.CurrentLevel];
            if (price <= coins) any = true;
            if (goal == null || price < goal.Upgrade.Prices[goal.Upgrade.CurrentLevel]) goal = row;
        }
        foreach (var row in _rows)
        {
            int level = row.Upgrade.CurrentLevel;
            bool done = level >= row.Upgrade.MaxLevel;
            int price = done ? 0 : row.Upgrade.Prices[level];
            bool enough = !done && coins >= price;
            row.Back.color = done ? Ice : enough ? Color.white : (Color)UiKit.Paper;
            for (int i = 0; i < row.Boxes.Length; i++) row.Boxes[i].color = i < level ? Full : (Color)Color.white;
            row.Done.gameObject.SetActive(done);
            row.Button.gameObject.SetActive(!done);
            bool promise = !any && row == goal && RunProgress.LastEarned > 0 && price - coins <= RunProgress.LastEarned;
            row.About.text = promise ? "<b>" + Localization.Get("desk.oneMore") + "</b>" : Localization.Format(row.Upgrade.TitleKey + ".about", row.Upgrade.AmountPerLevel);
            row.About.color = promise ? Green : (Color)UiKit.Ink;
            row.Coin.enabled = enough;
            row.Price.text = enough ? "<b>" + price + "</b>" : done ? "" : Localization.Format("shop.missing", price - coins);
            row.Price.fontSizeMax = enough ? 28 : 24;
            row.Price.rectTransform.anchoredPosition = new Vector2(enough ? 16f : 0f, 0f);
            row.Price.color = enough ? UiKit.Ink : Grey;
            var border = new Vector4(10, 10, 10, 10);
            row.Face.sprite = UiKit.Sliced(enough ? "xp button" : "xp button disabled", border, 1f);
        }
    }

    private void Click(Row row)
    {
        int level = row.Upgrade.CurrentLevel;
        if (level >= row.Upgrade.MaxLevel) return;
        int price = row.Upgrade.Prices[level];
        if (!GameDataManager.Instance.TrySpendCoin(price)) { Refuse(row, price); return; }
        // Money and level are saved at once, the rest is only a picture.
        GameDataManager.Instance.SaveUpgradeLevel(row.Upgrade.Type, level + 1);
        _flying = row;
        _from = _shown;
        Sfx.Play(Sound.Tick, .3f, 1.6f);
        Sfx.Play(Sound.Bought, .7f, 1f, .12f);
        row.Bought = 0f;
        row.NewBox = level;
        row.Box = default;
        if (Juice.Motion <= 0f) row.Bought = .4f;
        else row.Boxes[level].color = Color.white;
        row.Hop.Speed = 2f * Juice.Motion;
        Bought?.Invoke((int)row.Upgrade.Type);
    }

    // The coin sets off for the button, sees how far the money goes and walks back.
    private void Refuse(Row row, int price)
    {
        row.Refused = 0f;
        Refused?.Invoke();
        Sfx.Play(Sound.Pop, .25f, 1.4f);
        Sfx.Play(Sound.Tick, .25f, .7f, .54f);
        _balanceHop.Speed = 90f * Juice.Motion;
        _ghostTo = row;
        _ghostAge = 0f;
        _ghostReach = Mathf.Min(.85f, GameDataManager.Instance.GetCoin() / (float)price);
        _ghost.gameObject.SetActive(Juice.Motion > 0f);
    }

    private Vector2 LocalOf(Transform other) => transform.InverseTransformPoint(other.position);

    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        var over = UnityEngine.EventSystems.EventSystem.current ? UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject : null;
        bool dark = false;
        foreach (var row in _rows)
        {
            bool hover = row.Button.gameObject.activeSelf && (over == row.Button.gameObject ||
                RectTransformUtility.RectangleContainsScreenPoint((RectTransform)row.Back.transform, Input.mousePosition, null));
            if (hover && !row.Ring.activeSelf) row.Hop.Speed += .9f * Juice.Motion;
            row.Ring.SetActive(hover);
            float hop = row.Hop.Step(0f, 5f, .35f, dt);
            row.Icon.localScale = new Vector3(1f - hop * .5f, 1f + hop, 1f);
            if (row.Refused < .5f)
            {
                row.Refused += dt;
                bool on = row.Refused < .28f;
                dark |= on;
                row.ButtonBody.anchoredPosition = row.ButtonHome + Vector2.right * (on ? Mathf.Sin(row.Refused * 70f) * 9f * (1f - row.Refused / .28f) * Juice.Motion : 0f);
                row.Price.color = on ? Color.white : (Color)Grey;
                row.Face.color = on ? (Color)UiKit.Ink : Color.white;
            }
            if (row.Bought >= 2f) continue;
            float before = row.Bought;
            row.Bought += dt;
            int step = Mathf.Min(3, (int)(row.Bought / .119f));
            row.Install.gameObject.SetActive(row.Bought < .4f && step > 0);
            row.Install.sizeDelta = new Vector2(640f * Jumps[step], 80f);
            if (step != (int)(before / .119f) && row.Bought < .4f) Sfx.Play(Sound.Tick, .25f, .9f + step * .15f);
            if (before < .4f && row.Bought >= .4f)
            {
                Paint();
                row.Box.Value = .6f * Juice.Motion;
                row.Hop.Speed = 3.2f * Juice.Motion;
            }
            if (row.Bought < .4f) continue;
            float glow = Mathf.Clamp01((row.Bought - .4f) / .4f);
            Color rest = row.Upgrade.CurrentLevel >= row.Upgrade.MaxLevel ? Ice : row.Price.color == Grey ? UiKit.Paper : (Color)Color.white;
            row.Back.color = Color.Lerp(Mint, rest, glow);
            row.Boxes[row.NewBox].transform.parent.localScale = Vector3.one * (1f + row.Box.Step(0f, 6f, .35f, dt));
        }
        _balanceBack.color = dark ? UiKit.Ink : Color.clear;
        _balance.color = dark ? Color.white : (Color)UiKit.Ink;
        _balanceBody.localScale = Vector3.one * (1f + Mathf.Clamp(_balanceHop.Step(0f, 6f, .35f, dt) * .02f, -.1f, .1f));
        Balance();
        Coins();
        Ghost(dt);
    }

    private void Balance()
    {
        int now = GameDataManager.Instance.GetCoin();
        if (_flying != null && _flying.Bought < .4f) _shown = Mathf.Lerp(_from, now, Mathf.Clamp01(_flying.Bought / .35f));
        else _shown = now;
        int value = Mathf.RoundToInt(_shown);
        if (value == _last) return;
        _last = value;
        _balance.text = value.ToString();
    }

    private int _last = -1;

    private void Coins()
    {
        bool live = _flying != null && _flying.Bought < .42f && Juice.Motion > 0f;
        for (int i = 0; i < _coins.Length; i++)
        {
            float k = live ? (_flying.Bought - i * .04f) / .28f : -1f;
            bool on = k > 0f && k < 1f;
            if (_coins[i].gameObject.activeSelf != on) _coins[i].gameObject.SetActive(on);
            if (!on) continue;
            float e = k * k * (3f - 2f * k);
            _coins[i].anchoredPosition = Vector2.Lerp(LocalOf(_balanceBody) + new Vector2(-112, 0), LocalOf(_flying.Boxes[_flying.NewBox].transform), e)
                + new Vector2(Mathf.Sin(k * Mathf.PI) * (30f + i * 14f), Mathf.Sin(k * Mathf.PI) * 40f);
            _coins[i].localRotation = Quaternion.Euler(0f, 0f, k * -220f);
        }
    }

    private void Ghost(float dt)
    {
        if (_ghostAge > .54f) return;
        _ghostAge += dt;
        if (_ghostAge > .54f) { _ghost.gameObject.SetActive(false); _balanceHop.Speed += 60f * Juice.Motion; return; }
        float k = _ghostAge < .22f ? 1f - Mathf.Pow(1f - _ghostAge / .22f, 3f) : _ghostAge < .34f ? 1f : 1f - Mathf.Pow((_ghostAge - .34f) / .2f, 2f);
        _ghost.anchoredPosition = Vector2.Lerp(LocalOf(_balanceBody) + new Vector2(-112, 0), LocalOf(_ghostTo.ButtonBody), k * _ghostReach);
        _ghost.localRotation = Quaternion.Euler(0f, 0f, _ghostAge > .22f && _ghostAge < .34f ? Mathf.Sin(_ghostAge * 60f) * 10f : 0f);
    }
}
