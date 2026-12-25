# Feel plan: Cursed Cursor

**Verdict: FIX.** Hits already feel good. Between hits the picture freezes, and every scene change is a cut.

**Clock.** All four level tracks measure **126.0 BPM, exactly 128 beats, first beat about 0.02 s in**. A quarter beat is 0.119 s, or 8.4 drawings per second: the hand-drawn range. One clock can drive all idle motion.

**Notation.** S(hz, damping) is a spring, u a world unit (108 px at 1080p), qb a quarter beat. Numbers are starting values for `VirusTuning`.

## 1 and 2. Inventory and recipes

|Item|Moves today|Dead or weak|Recipe|P|
|---|---|---|---|---|
|Pointer, arena|Tilt, stretch, trail|**Freezes in the world while the camera pans** or cards are open|Picture always follows the mouse, strokes stay blocked. Rest: tilt ±1.5°, 4 beats, stepped|P0|
|Pointer, desktop|Nothing, OS arrow|Not the arena pointer|Same sword everywhere, press squash 12%, S(7,.4)|P1|
|Heads (hunter, thrower, passive, runt)|Hop, lean, breath, flash, recoil|Random phase, ignore pointer, hunter dash has no release pop|Hop on beat, look .07u S(4,.5), boil tilt ±.9° per qb, lean back 10° in warning, `Kick()` on dash|P0|
|Spam window|Breath, warn pose|Rest is one drawing|Every 4 beats: 6° shiver, 3 qb, S(8,.3)|P1|
|Eye|Pupil tracks|No blink, pupil snaps|Pupil S(6,.55). Blink: y .15 for 1 qb, every 5 to 9 beats, never in warning|P1|
|Gate|Thumb on spring|Body still|Body follows thumb: tilt 3°, 1 qb late|P1|
|Bin|Poses|Rest still|Hop 5% on beat 4|P2|
|Padlock|Key turns|Closed state looks inert|Rattle ±4°, 3 qb, every 4 beats. Blocked cut: 10° S(9,.25)|P1|
|Error boss|Breath, stage drawings|Feels light|Sway 2° over 8 beats. Stage: squash .8/1.25, hold .12 s, S(3,.35)|P1|
|Shadow boss|Dash drawing|Starts and stops dead|Before dash pull back .35u; stretch 1.25/.8 in flight; land squash S(5,.35)|P1|
|Firewall boss|Stage drawings|Rest still|Flare: y +6% on beats 1 and 3, S(5,.4)|P2|
|Hansette|Breath, final drawing|Least alive, should be most|Look .12u, head tilt 5° toward the pointer, laugh: 4 hops of .12u when you are hit|P1|
|Bullets|Birth overshoot|Slide like stickers|Rotate 45° per qb. **Radius and path never change**|P2|
|Mines|Hot blink, size steps|Blink reaches about 9 per second|Cap at 3 per second; size carries urgency|P1|
|Freeze windows|Hourglass, cut has no effect|Frame is dead|Crossing: 5° tilt plus 4% squash, S(6,.3). Collider stays|P1|
|Folders|Shake on cut|Rest still|One folder per 4 beats lifts 4%. Hit: S(8,.3)|P2|
|Hazard tiles|Flames 8 fps|Turn on instantly|Flames pop 0, 1.2, 1 in .12 s. Tile edge never moves|P2|
|Hedges, flowers|Rot cells|**Biggest still area on screen**|Shader sway .035u, 4 beats, stepped per qb, phase by position|P0|
|Grass floor|Rot cells|Dead|No idle, wake and ring only, 30% strength|P0|
|Doors|Badge sine pulse|Hedge vanishes in one frame|Rustle ±.06u for 2 qb, then two halves shrink with overshoot .18 s. Badge pops S(6,.35)|P1|
|Room transition|Camera damping, glitch|Pointer stuck behind|Pointer fix, new room lands with a ring|P0|
|Minimap|Live picture|No event|Punch 6% on entering a room|P2|
|Health number and bar|Punch, bar jumps|Overlapping punches fight over scale|Bar S(5,.6) plus white ghost .35 s late. Heart beats every 2 beats, every beat when low|P0|
|Enemies count|Nothing|Dead|Face icon hops on each kill, tilt 8°|P0|
|Coins number|Punch|**Changes .55 s before the coin arrives**|Count when the coin lands, squash S(6,.35)|P0|
|Virus meter|Fills|Linear `MoveTowards`|S(4,.45), newest segment shivers 1 px per qb|P1|
|Card slots|Appear|Pop in instantly|Card flies from panel to slot .35 s, slot squash|P1|
|Objective hint|Text swap|Instant|Drop 14 px, S(6,.5), only when text changes|P2|
|Boss bar|Appears, ghost|Appears instantly; linear ghost|Drops in S(4,.5); fill S(8,.7), ghost S(2,1); jolts 5 px per hit|P1|
|Cards|Deal, hover, take|Static between|Icon tilt ±2°, phase per card. Hover icon +8%|P1|
|Hansette toast|Slides, face hops|Leaves instantly|Exit: up 10 px, then down 190 px in .2 s|P2|
|Puff, shards, trail|Good|No link to floor|Leave. Add ring|P0|
|Desktop icons|Nothing|Dead|One icon per 4 beats does a tilt of 4°. Hover S(6,.4) +6%|P1|
|Launcher|Demo plays|Window and Play button still|Play breathes 2% every 2 beats, tilts to the pointer 2°; window opens .85 to 1, S(5,.5)|P0|
|Shop|Nothing|Buying rebuilds the whole desktop|Row squash, level box pops, coin number rolls. Refused: shake 8 px|P1|
|Buttons|Sprite swap|No body|Hover +4%, press .94, release S(8,.35)|P1|
|Taskbar tabs|Nothing|Windows vanish|Close shrinks window into its tab .18 s, tab bounces|P1|
|Error window trails|Bounce, tremble|Fine|Slow to the beat: one copy per qb|P2|
|Wallpaper, desktop hedge|Nothing|Dead|Hedge sways; wallpaper stays calm|P1|
|Result, game over, pause|Nothing|Pop in, hard cut out|Window S(5,.5) from .85, earned coins count up; see links 7 and 8|P1|

## 3. Links between systems

1. **Wake.** Pointer speed bends hedge and grass within 0.8u, up to .09u, and they spring back late.
2. **Kill ring.** Each kill sends a ring at 14u/s. Hedge, windows and HUD react when it reaches them.
3. **Coins land.** Coin flies, lands, then the number counts and bounces.
4. **Eyes on you.** Enemies, Hansette and the Play button lean to the pointer.
5. **One beat.** Hops, hedges, heart and icons share the clock. Attacks do *not*, so timing stays fair.
6. **One pointer.** Same sword on desktop, cards, pause and arena. In menus its tip marks the click; in combat its centre does.
7. **Desktop to arena.** Launcher window dips to .96 for .08 s, then grows until its frame leaves the screen. Its floor becomes the arena floor. The taskbar stays put.
8. **Death to desktop.** Sword breaks, last frame shrinks into the launcher window (.45 s), toast speaks.
9. **Damage spreads.** A hit on you breaks the floor (exists), jolts health, and makes Hansette laugh.
10. **Card taken.** Card flies to its slot, virus meter fills, room heaves, .15 s apart.

## 4. Order

- **P0:** A `Juice` helper · B enemies · C hedge, wake, ring · D pointer follows · E coins and HUD · F desktop to arena.
- **P1:** links 6, 8, 10, boss weight, desktop icons and windows, shop, doors.
- **P2:** the rest.

C removes most of "static"; D and F most of "disconnected".

### P0 sketches (not compiled)

**A. New `Effects/Juice.cs`**, created like `Glitch`. It owns scale and rotation only, never position. Skip objects already scaled by code (`Reveal`, `Take`).

```csharp
public struct Spring {
  public float Value, Speed;
  public float Step(float target, float hz, float damping, float dt) {
    float w = hz * 6.2832f;
    for (dt = Mathf.Min(dt, .05f); dt > 0f; dt -= .008f) {
      float h = Mathf.Min(dt, .008f);
      Speed += (w * w * (target - Value) - 2f * damping * w * Speed) * h;
      Value += Speed * h;
    }
    return Value;
  }
}
public sealed class Juice : MonoBehaviour {
  public sealed class Item {
    internal Transform T; internal Vector3 Size;
    internal float Tilt, Breath, Phase, RingAt; internal Spring Pop;
    public void Punch(float speed) => Pop.Speed += speed * Motion;
  }
  static readonly List<Item> Items = new(64);
  public static float Beat, Motion = 1f;   // Beat runs 0..128
  static Vector4 _ring; static float _ringAge = 9f;

  public static Item Add(Transform t, float tilt, float breath) {
    var i = new Item { T = t, Size = t.localScale, Tilt = tilt, Breath = breath, Phase = Items.Count * 1.7f };
    Items.Add(i); return i;
  }
  public static void Ring(Vector2 at, float power) {
    _ring = new Vector4(at.x, at.y, 0, power * Motion); _ringAge = 0f;
    var cam = Camera.main;
    foreach (var i in Items) if (i.T) i.RingAt = Time.unscaledTime +
      Vector2.Distance(at, cam.ScreenToWorldPoint(i.T.position)) / 14f;
  }
  void Update() {
    float dt = Time.unscaledDeltaTime;
    Beat += dt * 2.1f;
    if (LevelAudio.Instance) { // add: musicSource.time
      float off = Mathf.Repeat((LevelAudio.Instance.MusicTime - .02f) * 2.1f - Beat + 64f, 128f) - 64f;
      Beat += off * Mathf.Min(1f, dt * 4f);
    }
    Beat = Mathf.Repeat(Beat, 128f);
    float step = Mathf.Floor(Beat * 4f) / 4f;
    for (int n = Items.Count - 1; n >= 0; n--) {
      var i = Items[n];
      if (!i.T) { Items.RemoveAt(n); continue; }
      if (i.RingAt > 0f && Time.unscaledTime >= i.RingAt) { i.RingAt = 0f; i.Punch(1.5f); }
      float wave = Mathf.Sin((step + i.Phase) * Mathf.PI * .5f) * Motion;
      float s = 1f + Mathf.Clamp(i.Pop.Step(0f, 6f, .35f, dt), -.25f, .25f) + wave * i.Breath;
      i.T.localScale = new Vector3(i.Size.x * s, i.Size.y / s, i.Size.z);
      i.T.localRotation = Quaternion.Euler(0, 0, wave * i.Tilt);
    }
    _ringAge += dt; _ring.z = _ringAge * 14f;
    var ring = _ring; ring.w *= Mathf.Max(0f, 1f - _ringAge / .7f);
    Shader.SetGlobalVector("_Ring", ring);
    Shader.SetGlobalFloat("_BeatStep", step * 4f);
    // _Wake: xy pointer, zw = two Springs(3, .35) toward MoveDirection * speed01 * .09
  }
}
```

**B. `EnemyVisual.Show`.** In `Awake`, `_phase = Random.Range(0, 2) * .5f`.

```csharp
if (dt > 0f) _beat = Juice.Beat + _phase;        // hit stop still freezes
float hop = Mathf.Abs(Mathf.Sin(_beat * Mathf.PI)) * walk;
float calm = (1f - Warning) * Juice.Motion;
Vector2 look = Vector2.ClampMagnitude((Vector2)(CursorManager.Instance.transform.position - root) * .03f, .07f) * calm;
_lookX.Step(look.x, 4f, .5f, dt); _lookY.Step(look.y, 4f, .5f, dt);
float boil = ((int)(_beat * 4f) & 1) == 0 ? .9f : -.9f;
// localPosition += (_lookX.Value, _lookY.Value); rotation += boil * calm
```
Breath uses `Mathf.Sin(_beat * Mathf.PI)`. `MeleeEnemyManager.StartAttack` calls `Visual.Kick()`.

**C. `Rot.shader`, start of `Frag`.** `RoomDecay.Build` sets `_ToUv` and `_Sway` (hedge .035, floor 0); both go in the CBUFFER.

```hlsl
float2 w = i.world + _Room.xy, p = w - _Wake.xy, q = w - _Ring.xy;
float r = length(q) - _Ring.z;
float2 d = float2(sin(_BeatStep * .3927 + w.x * .8 + w.y * 1.3), 0) * _Sway;
d += (_Wake.zw * exp(-dot(p, p) * 1.6) + normalize(q + .001) * _Ring.w * exp(-r * r * 6)) * (_Sway > 0 ? 1 : .3);
i.uv -= d.x * _ToUv.xy + d.y * _ToUv.zw;
```
```csharp
var b = renderer.sprite.bounds.size; var t = renderer.transform;
Vector3 x = t.InverseTransformVector(Vector3.right), y = t.InverseTransformVector(Vector3.up);
block.SetVector(ToUv, new Vector4(x.x / b.x, x.y / b.y, y.x / b.x, y.y / b.y));
```
`GameFeel.PlayEnemyDeath` calls `Juice.Ring(position, isLast ? .14f : .07f)`.

**D. `CursorManager`.** First line of `SampleMouse`: `_shown = (Vector2)_camera.ScreenToWorldPoint(pixel);`. In `MovePicture`: `_picture.position = _shown - GameFeel.Instance.ShakeOffset;`. Root and collider still wait, so no hit rule changes. Hide it while the OS arrow shows, until link 6.

**E. Coins.** `BaseEnemyManager.Die` passes the award to `Fx.Coin(at, amount)` and drops `SetCoinAmount`. When a `Mode.Fly` bit ends, `Fx.Update` calls:

```csharp
public void CoinLanded(int amount) { SetCoinAmount(_coin + amount); _coinItem.Punch(5f); }
```
`Juice.Item` replaces `Punch` everywhere in the HUD.

**F. New `UI/Portal.cs`**, kept between scenes, canvas order 32000. Launcher Play calls `Portal.Enter(window, "Level" + n)`.

```csharp
IEnumerator Grow(Rect from, Rect past, string scene) { // past: frame outside the screen
  var load = SceneManager.LoadSceneAsync(scene); load.allowSceneActivation = false;
  for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / .5f) {
    float k = _curve.Evaluate(t); // 0, -.04 at .16, 1.02 at .85, 1
    _frame.anchoredPosition = Vector2.LerpUnclamped(from.center, past.center, k);
    _frame.sizeDelta = Vector2.LerpUnclamped(from.size, past.size, k);
    yield return null;
  }
  load.allowSceneActivation = true;
  while (!DungeonController.Instance || DungeonController.Instance.InTransition) yield return null;
  _frame.gameObject.SetActive(false); Juice.Ring(Vector2.zero, .14f);
}
```

## 5. Limits

- **Fight budget:** hedge sway, enemy idle, one ring, heart. Everything else rests. Sway halves above 40 bullets. Warnings switch off that enemy's idle.
- **Never move:** colliders, bullet paths, hazard edges, telegraph lines, text being read.
- **Reduced motion:** `Juice.Motion` 0 stops sway, ring, tilt and boil, and Portal becomes a .15 s fade. Coins and bars still update.
- **Flashes, 3 per second at most:** over today: attack line (3.3), spawn marker (5), mines (up to 9), invulnerable blink (5), repeat hits on a boss (4.5). Small areas, but cap them.
- **WebGL:** sway adds two `exp` and one `sin` per pixel to a shader that already reads five textures. Measure it. Keep items under 64; give moving UI its own nested Canvas.

**Check by playing:** beat sync in a browser, hedge edges (tight meshes may clip the sway), whether .07u looking disturbs aim.

## Open questions

1. Motion setting: reuse the Screen Shake toggle (recommended, quick), or add a 0 to 100% slider?
2. After death: shrink straight to the desktop (recommended), or keep the Game Over window first?
