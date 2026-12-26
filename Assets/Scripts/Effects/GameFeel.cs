using System.Collections;
using UnityEngine;

// Hit stop, screen shake and effects of the fight. All amounts are set on the GameFeel prefab.
// Runs after Cinemachine, so the shake is added to the final camera position.
[DefaultExecutionOrder(1000)]
public class GameFeel : MonoBehaviour
{
    [System.Serializable]
    private struct Impact
    {
        public float HitStop;
        public float ShakeAmount;
        public float ShakeTime;
    }

    private const string ScreenShakeKey = "ScreenShake";
    private const float ShakeSpeed = 28f;

    [Header("Effects")]
    [SerializeField] private SpriteEffect slashPrefab;
    [Tooltip("Direction of the slash sprite in degrees")]
    [SerializeField] private float slashAngle = 135f;

    [Header("Impacts, from small to big")]
    [SerializeField] private Impact cursorHit;
    [SerializeField] private Impact lastEnemyDeath;
    [SerializeField] private Impact cursorDeath;

    public static GameFeel Instance;

    public static bool IsScreenShakeOn
    {
        // Asked by every moving thing in every frame, so it is read only once.
        get => (_shakeSetting < 0 ? _shakeSetting = PlayerPrefs.GetInt(ScreenShakeKey, 1) : _shakeSetting) == 1;
        set => PlayerPrefs.SetInt(ScreenShakeKey, _shakeSetting = value ? 1 : 0);
    }

    private static int _shakeSetting = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Forget() { _shakeSetting = -1; _named = 0; }

    // The cursor removes this from its position, so a shake never moves it into an enemy
    public Vector2 ShakeOffset { get; private set; }

    private Camera _camera, _wipe;
    private int _viewWidth, _viewHeight;
    private Coroutine _hitStop;
    private float _shakeAmount;
    private float _shakeTime;
    private float _shakeTimer;

    private void Awake()
    {
        Instance = this;
        _camera = Camera.main;
        // A new run starts without cards, so every curse may say its name again.
        _named &= RunProgress.CardMask;
        FitRoom();
    }

    private void FitRoom()
    {
        if (Screen.width == _viewWidth && Screen.height == _viewHeight) return;
        _viewWidth = Screen.width;
        _viewHeight = Screen.height;
        if (_viewWidth == 0 || _viewHeight == 0) return;

        // Keep side doors reachable on narrow displays and adjacent rooms off widescreens.
        const float roomAspect = 16f / 9f;
        float ratio = (float)_viewWidth / _viewHeight / roomAspect;
        float width = Mathf.Min(1f, 1f / ratio);
        float height = Mathf.Min(1f, ratio);
        _camera.rect = new Rect((1f - width) * .5f, (1f - height) * .5f, width, height);

        // Nothing draws beside the room, so the last red flash would stay there. This camera wipes the whole screen first.
        if (!_wipe)
        {
            _wipe = new GameObject("Wipe").AddComponent<Camera>();
            _wipe.transform.SetParent(transform, false);
            _wipe.orthographic = true;
            _wipe.cullingMask = 0;
            _wipe.depth = _camera.depth - 10f;
            _wipe.clearFlags = CameraClearFlags.SolidColor;
            _wipe.backgroundColor = UiKit.Ink;
        }
        _wipe.enabled = width < .999f || height < .999f;
    }

    internal void PlayEnemyHit(Vector2 position, Vector2 direction, bool boss = false)
    {
        var t = VirusTuning.I.Fight;
        Slash(position, direction).Resize(t.SlashSize);
        LevelAudio.Instance.PlayCursorAttack();
        // Only a death shakes the room.
        Play(new Impact { HitStop = boss ? t.BossHitStop : VirusTuning.I.HitStop });
        Sfx.Play(Sound.Thud, boss ? .55f : .35f, boss ? .9f : 1.5f, .05f);
        if (boss) Fx.Slit(position, direction);
        Fx.Stir(position, direction, t.Flow.CutSpeed);
        Fx.Chips(position, direction, boss ? t.HitPieces * 2 : t.HitPieces, 35f, 9f, new Vector2(.18f, .3f), new Vector2(.5f, .9f));
    }

    // ------------------------------------------------ numbers and curses

    private static readonly string[] CurseIcons =
    {
        "curse_copy", "curse_quarantine", "curse_shield", "curse_fork", "curse_drag", "curse_clipboard",
        "curse_defrag", "curse_autosave", "curse_track", "curse_recycle", "curse_zip"
    };
    // Cards whose curse has been named in this run
    private static int _named;
    private readonly float[] _curseAt = new float[CurseIcons.Length];
    private FightNumbers _numbers;
    private FightNumbers Numbers => _numbers ? _numbers : _numbers = new GameObject("Numbers").AddComponent<FightNumbers>();

    internal void Number(Vector2 at, string text, NumberKind kind, object owner = null)
    {
        // The pointer writes its number after it has lost the health and before the restore point is asked.
        if (kind == NumberKind.Hurt) _fatal = CursorManager.Instance.CursorHealth <= 0;
        Numbers.Show(at, text, kind, owner);
    }
    private bool _fatal;
    internal bool NumberNear(Rect box, float distance) => _numbers && _numbers.Near(box, distance);
    // The same without making a string.
    internal void Number(Vector2 at, int amount, NumberKind kind, object owner = null) => Numbers.Show(at, amount, kind, owner);

    // ------------------------------------------------ a guardian is brought in: only it and its name

    private float _aloneUntil, _nextCurse;
    private int _waiting;
    internal static bool BossAlone => Instance && Time.time < Instance._aloneUntil;
    internal void LeaveAlone(float seconds) => _aloneUntil = Time.time + seconds;

    // What the cards did in that time is shown afterwards, one after the other.
    private void ShowWaiting()
    {
        if (_waiting == 0 || BossAlone || Time.time < _nextCurse) return;
        int i = 0;
        while ((_waiting & 1 << i) == 0) i++;
        _waiting &= ~(1 << i);
        _nextCurse = Time.time + VirusTuning.I.Fight.CurseGap;
        RunHud.CurseHit((RunProgress.Permission)i);
    }

    // The name of a curse stands above its card in the bar. In the room only its small picture comes.
    internal void Curse(RunProgress.Permission card, Vector2 at)
    {
        int i = (int)card;
        if (BossAlone) { _waiting |= 1 << i; return; }
        // Has its own pause between two jumps.
        RunHud.CurseHit(card);
        if (Time.unscaledTime < _curseAt[i]) return;
        var t = VirusTuning.I.Fight;
        _curseAt[i] = Time.unscaledTime + t.CurseEvery;
        var icon = VirusArt.Get(CurseIcons[i]);
        if (icon) Numbers.Show(at + Vector2.up * .5f, "", NumberKind.Curse, icon, t.CurseIcon);
        // Heard only the first time in a run.
        if ((_named & 1 << i) != 0) return;
        _named |= 1 << i;
        Sfx.Play(Sound.Curse, .5f);
        LevelAudio.Instance.Duck(.14f, .3f);
    }

    public void PlayBlocked(Vector2 position, Vector2 direction)
    {
        Fx.Shards(position, Color.white, 4, -direction, 3f);
        LevelAudio.Instance.PlayCopyAttack();
    }

    public void PlayPhase()
    {
        Play(lastEnemyDeath);
        LevelAudio.Instance.PlayEnemyDeath();
        LevelAudio.Instance.Duck(.05f, .5f);
        BarBody.Middle(10f);
        RunHud.Tip(4f);
    }

    public void PlayCopyHit(Vector2 position, Vector2 direction)
    {
        Slash(position, direction).AsEcho();
        LevelAudio.Instance.PlayCopyAttack();
    }

    private SpriteEffect Slash(Vector2 position, Vector2 direction)
    {
        float angle = Vector2.SignedAngle(Vector2.right, direction) - slashAngle;
        return Instantiate(slashPrefab, position, Quaternion.Euler(0f, 0f, angle));
    }

    // The last enemy of a room ends a sentence: longer stop, wider ring, the music holds its breath for one beat.
    public void PlayEnemyDeath(Vector2 position, bool isLast, bool roomDone = false)
    {
        var t = VirusTuning.I;
        var f = t.Fight;
        Play(isLast ? new Impact { HitStop = f.BossStop, ShakeAmount = lastEnemyDeath.ShakeAmount, ShakeTime = lastEnemyDeath.ShakeTime } :
            roomDone ? new Impact { HitStop = f.RoomShake.x, ShakeAmount = f.RoomShake.y, ShakeTime = f.RoomShake.z } :
            new Impact { HitStop = f.DeathStop, ShakeAmount = f.DeathShake.x, ShakeTime = f.DeathShake.y });
        Fx.Killed();
        if (roomDone && !isLast) Fx.RoomDone();
        Juice.Ring(position, isLast ? t.RingPowerLast : roomDone ? .14f : t.RingPower);
        if (isLast || roomDone) BarBody.Middle(isLast ? 24f : 14f);
        if (!isLast && !roomDone) { LevelAudio.Instance.PlayEnemyDeath(); return; }
        Sfx.Play(Sound.Death, 1f, isLast ? .6f : .8f);
        LevelAudio.Instance.Duck(isLast ? 0f : .14f, isLast ? .7f : .48f);
        if (isLast) Shot(BossEnd(position));
    }

    // The pointer itself brings the sound, the number and the red line.
    public void PlayCursorHit()
    {
        Play(new Impact { HitStop = VirusTuning.I.Fight.HurtStop, ShakeAmount = cursorHit.ShakeAmount, ShakeTime = cursorHit.ShakeTime });
        var dose = VirusTuning.I.Fight.HurtGlitch;
        Glitch.Kick(dose.x, dose.y);
        Fx.Calm();
        // Only a living pointer comes here. If the blow took everything, the restore point has just been used.
        if (!_fatal) return;
        _fatal = false;
        Vector2 at = CursorManager.Instance.transform.position;
        BaseEnemyManager.PushAway(DungeonController.Instance.CurrentRoom, at);
        Numbers.Restored(VirusTuning.I.RestoreHealth);
        Juice.Ring(at, VirusTuning.I.RingPowerLast);
    }

    public void PlayCursorDeath(Vector2 position) => Shot(CursorDeath(position));

    // ------------------------------------------------ the camera: a print held in a hand

    private const float Near = 4.8f, Wide = 5f;
    private static readonly int FocusId = Shader.PropertyToID("_Focus");
    private Vector2 _lean, _leanFrom, _leanTo;
    private float _size = Wide, _sizeFrom, _sizeTo = Wide, _roll, _rollFrom, _rollTo, _frameAge = 1f, _frameTime = 1f;
    private Vector3 _focus;
    private float _focusFrom, _focusTo, _focusAge = 1f, _focusTime = 1f, _focusNow;
    private Coroutine _shot;

    // 5 is the fight, 4.8 is a show. Never leaves the room: the lean is cut to what the closer picture leaves free.
    internal void Frame(Vector2 lean, float size, float roll, float seconds)
    {
        if (Juice.Motion <= 0f) { lean = Vector2.zero; size = Wide; roll = 0f; seconds = 0f; }
        size = Mathf.Clamp(size, Near, Wide);
        roll = Mathf.Clamp(roll, -1.3f, 1.3f);
        float w = size * 16f / 9f, r = Mathf.Abs(roll) * Mathf.Deg2Rad;
        float x = Mathf.Max(0f, 9f - w * Mathf.Cos(r) - size * Mathf.Sin(r)), y = Mathf.Max(0f, 5f - size * Mathf.Cos(r) - w * Mathf.Sin(r));
        _leanFrom = _lean; _sizeFrom = _size; _rollFrom = _roll;
        _leanTo = new Vector2(Mathf.Clamp(lean.x, -x, x), Mathf.Clamp(lean.y, -y, y));
        _sizeTo = size; _rollTo = roll;
        _frameAge = 0f;
        _frameTime = Mathf.Max(.001f, seconds);
    }

    // The colour leaves everything around a square, in four steps, like the old shutdown screen.
    internal void Focus(Vector2 at, float half, float amount, float seconds)
    {
        if (amount > 0f) _focus = new Vector3(at.x, at.y, half);
        _focusFrom = _focusNow;
        _focusTo = amount;
        _focusAge = 0f;
        _focusTime = Mathf.Max(.001f, seconds);
    }

    private void Shot(IEnumerator steps)
    {
        if (_shot != null) StopCoroutine(_shot);
        _shot = StartCoroutine(steps);
    }

    private static IEnumerator Hold(float seconds)
    {
        for (; seconds > 0f; seconds -= Mathf.Min(Time.unscaledDeltaTime, .034f)) yield return null;
    }

    // Each guardian moves the camera its own way. Runs beside the marker and ends before the first warning.
    internal void BossShot(int level, Vector2 at, float birth)
    {
        LeaveAlone(birth + VirusTuning.I.Fight.BossAlone);
        // Everything holds its breath, then feels the weight.
        LevelAudio.Instance.Duck(.05f, .45f);
        StartCoroutine(Weight(birth));
        Shot(BossIn(level, at, birth));
    }

    private static IEnumerator Weight(float wait)
    {
        yield return new WaitForSeconds(wait);
        BarBody.Middle(18f);
        RunHud.Tip(4f);
    }

    private IEnumerator BossIn(int level, Vector2 at, float birth)
    {
        Vector2 room = DungeonController.Instance.CurrentRoom.transform.position;
        Focus(at, 2.5f, .85f, .3f);
        switch (level)
        {
            case 0:
                // The picture hangs like the window: three hard steps, then the sign drops on it.
                for (int i = 0; i < 3; i++)
                {
                    Frame(new Vector2(-.4f + .2f * i, 0f), i == 0 ? 4.93f : i == 1 ? 4.87f : Near, 0f, 0f);
                    Sfx.Play(Sound.Tick, .4f, .8f - .1f * i);
                    BossActs.Stamp(at, i, birth - .07f * i);
                    yield return Hold(.07f);
                }
                yield return Hold(.14f);
                Frame(new Vector2(0f, -.1f), Near, 0f, .04f);
                yield return Hold(.05f);
                Frame(Vector2.zero, Near, 0f, .12f);
                yield return Hold(birth - .4f);
                break;
            case 1:
                // It leaves the player and goes with their shadow.
                Vector2 you = (Vector2)CursorManager.Instance.transform.position - room;
                Frame(new Vector2(you.x * .06f, Mathf.Clamp(you.y * .06f, -.15f, .15f)), Near, 0f, .1f);
                yield return Hold(.1f);
                if (Juice.Motion > 0f) StartCoroutine(CursorManager.Instance.Shed(at, Mathf.Max(.04f, (birth - .12f) / 6f)));
                Frame(new Vector2(0f, -.18f), Near, 0f, .3f);
                yield return Hold(.3f);
                Frame(new Vector2(0f, .18f), Near, 0f, .2f);
                yield return Hold(birth - .4f);
                break;
            case 2:
                // It walks up to the gate and is thrown back.
                yield return Hold(.15f);
                Frame(Vector2.zero, Near, 0f, .3f);
                yield return Hold(birth - .17f);
                Frame(Vector2.zero, Wide, 0f, .08f);
                break;
            default:
                StartCoroutine(BossActs.Unmask(at, birth));
                // She takes the print by the arm. The only time in the game that it tilts.
                float side = CursorManager.Instance.transform.position.x > room.x ? -1f : 1f;
                Frame(new Vector2(.3f * side, 0f), Near, 0f, .2f);
                yield return Hold(.2f);
                Frame(Vector2.zero, Near, 1.2f * side, .25f);
                yield return Hold(birth - .2f);
                Frame(Vector2.zero, Near, -.4f * side, .16f);
                yield return Hold(.16f);
                break;
        }
        // The wall is still being built when the camera is thrown back.
        if (level == 2) yield return Hold(.35f);
        Focus(at, 2.5f, 0f, .2f);
        if (level != 2) Frame(Vector2.zero, Wide, 0f, .35f);
        _shot = null;
    }

    // The frame closes with the guardian, then opens on the window that takes its place.
    private IEnumerator BossEnd(Vector2 at)
    {
        Vector2 room = DungeonController.Instance.CurrentRoom.transform.position, off = (at - room) * .15f;
        int level = VirusTuning.LevelIndex;
        Focus(at, 2.5f, .85f, .12f);
        Frame(off, Near, 0f, .06f);
        yield return Hold(.08f);
        // The room has its colours back before the guardian falls like a card (Fight.CardsFrom).
        if (level == 0)
            for (int i = 1; i <= 6; i++)
            {
                Frame(off * (1f - i / 6f), Near + .2f * i / 6f, 0f, .02f);
                Sfx.Play(Sound.Tick, .35f, 1.2f - .1f * i);
                yield return Hold(.04f);
            }
        else if (level == 1)
        {
            Frame(((Vector2)CursorManager.Instance.transform.position - room) * .06f, Near, 0f, .2f);
            yield return Hold(.24f);
        }
        else
        {
            Frame(new Vector2(0f, .18f), Near, 0f, .1f);
            yield return Hold(level == 2 ? .09f : .15f);
            Frame(new Vector2(0f, -.18f), Near, 0f, level == 2 ? .15f : .09f);
            yield return Hold(level == 2 ? .15f : .09f);
        }
        Focus(at, 2.5f, 0f, .16f);
        Frame(Vector2.zero, Wide, 0f, .15f);
        _shot = null;
    }

    // The one real stop of the game. Then the computer switches off its colours; whoever did it keeps theirs.
    private IEnumerator CursorDeath(Vector2 position)
    {
        StartCoroutine(CursorManager.Instance.Hang());
        yield return Hold(.2f);
        Vector2 room = DungeonController.Instance.CurrentRoom.transform.position;
        Fx.Puffs(position);
        Fx.Shards(position, Color.white, 16, Vector2.zero, 7f);
        Glitch.Kick(.5f, .2f);
        Play(cursorDeath);
        Sfx.Play(Sound.Thud, .7f, .5f);
        Focus(position, 1.5f, .85f, .3f);
        Frame((position - room) * .06f, Near, 0f, .08f);
        _shot = null;
    }

    private void Show()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
        _frameAge += dt;
        float t = Mathf.SmoothStep(0f, 1f, _frameAge / _frameTime);
        _lean = Vector2.Lerp(_leanFrom, _leanTo, t);
        _size = Mathf.Lerp(_sizeFrom, _sizeTo, t);
        _roll = Mathf.Lerp(_rollFrom, _rollTo, t);
        _camera.orthographicSize = _size;
        _camera.transform.SetPositionAndRotation(_camera.transform.position + (Vector3)_lean, Quaternion.Euler(0f, 0f, _roll));
        _focusAge += dt;
        _focusNow = Mathf.Lerp(_focusFrom, _focusTo, Mathf.Ceil(Mathf.Clamp01(_focusAge / _focusTime) * 4f) / 4f);
        Shader.SetGlobalVector(FocusId, new Vector4(_focus.x, _focus.y, _focus.z, _focusNow));
    }

    private void OnDisable() => Shader.SetGlobalVector(FocusId, Vector4.zero);

    private void Play(Impact impact)
    {
        // A small impact does not cut a bigger one
        if (impact.ShakeAmount >= CurrentShake())
        {
            _shakeAmount = impact.ShakeAmount;
            _shakeTime = impact.ShakeTime;
            _shakeTimer = 0f;
        }

        if (impact.HitStop > 0f)
        {
            // Many small hits together never freeze more than a tenth of each half second.
            if (Time.unscaledTime - _stopWindow > .5f)
            {
                _stopWindow = Time.unscaledTime;
                _stopSpent = 0f;
            }
            float stop = impact.HitStop >= .06f ? impact.HitStop : Mathf.Min(impact.HitStop, .1f - _stopSpent);
            // The longer of two overlapping stops wins. They never add up.
            float end = Time.unscaledTime + stop;
            if (stop <= 0f || end <= _stopEnd) return;
            _stopSpent += stop;
            _stopEnd = end;
            if (_hitStop != null)
            {
                StopCoroutine(_hitStop);
            }

            _hitStop = StartCoroutine(HitStop(stop));
        }
    }

    private float _stopWindow, _stopSpent, _stopEnd;

    private IEnumerator HitStop(float time)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(time);

        // Paused and finished games stay frozen
        if (!GameManager.Instance.IsFrozen)
        {
            Time.timeScale = 1f;
        }

        _hitStop = null;
    }

    private float CurrentShake()
    {
        if (_shakeTimer >= _shakeTime)
        {
            return 0f;
        }

        float left = 1f - _shakeTimer / _shakeTime;
        return _shakeAmount * left * left;
    }

    private void LateUpdate()
    {
        FitRoom();
        Show();
        ShowWaiting();
        float amount = IsScreenShakeOn ? CurrentShake() : 0f;
        _shakeTimer += Time.unscaledDeltaTime;

        float time = Time.unscaledTime * ShakeSpeed;
        ShakeOffset = new Vector2(Mathf.PerlinNoise(time, 0f) - 0.5f, Mathf.PerlinNoise(0f, time) - 0.5f) * (2f * amount);
        _camera.transform.position += (Vector3)ShakeOffset;
        // The camera has moved since the pointer was drawn. The hand must not notice.
        if (CursorManager.Instance) CursorManager.Instance.Settle();
    }
}
