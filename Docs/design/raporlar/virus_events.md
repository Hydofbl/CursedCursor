# Virus event director

Proposal. All numbers are starting values for `VirusTuning`.

**Core idea: Hansette has a hand.** A second, purple pointer with a "Hansette" name tag works in the player's computer. She selects, crops, drags and throws. Her hand arriving is the first cue of most events, and it appears on both the desktop and the arena, which ties the two together.

**Colours:** yellow and black = coming. Red = hurts. Purple = Hansette, never hurts by itself. White pointer = you, always.

**Limits from decisions:** D009 bans nested windows in the playable map, so arena events use cards, pointers and floor changes. Everything stays inside the game window (golge.md).

## 1. Candidates

Scores: surprise / spectacle / fairness / cheapness, 5 is best. ★ = build now.

**1 ★ Select and Delete** 5/4/5/4 = 18
See: her hand drags a selection box over you. Do: leave the box, or leave enemies in it. Surprise: she deletes her own side too.

**2 ★ Blue Room** 5/5/4/3 = 17
See: the floor turns blue and its error text becomes lanes. Do: move to unselected lines. Surprise: the crash screen is a place you fight in.

**3 ★ Into the Photo** (desktop) 4/5/5/3 = 17
See: Play sucks the whole desktop into the photo, then you are in it. Do: nothing. Surprise: hub and arena are one object.

**4 ★ Stuck at 99%** 4/3/5/4 = 16
See: Hansette installs herself on a progress bar. Do: cut the bar or finish the fight. Surprise: it hangs at 99%, your last chance.

**5 ★ Pointer Swarm** 4/4/4/4 = 16
See: eight pointers ring you and turn to face you. Do: slip between two. Surprise: your own shape is the arrow.

**6 ★ Solitaire** 4/5/4/3 = 16
See: her card bounces across the room leaving red copies. Do: avoid copies, cut the live card. Surprise: the desktop's victory trail is now a weapon.

**7 ★ Her Hand on the Desktop** 4/3/5/4 = 16
See: she drags your launcher away. Do: swipe through her hand. Surprise: the fighting verb works in the menu.

**8 ★ Crop** 4/4/4/3 = 15
See: crop handles close in on the room. Do: stay inside, cut a handle to push back. Surprise: the picture's edge becomes the wall.

**9 Ctrl+Z** 4/3/3/5 = 15
See: the last deleted enemy flies back together at half health. Do: cut it again. Surprise: she undoes you. Next in line. "Geri Al / Undo" is already a card, so it needs another name.

**10 Starfield** 3/5/3/4 = 15
See: lights off, bright bullets stream from the centre. Do: orbit outward. Surprise: the screensaver shoots.

**11 False Victory** 5/4/3/3 = 15
See: Hansette "dies", a win window opens, her face peels it off. Do: keep fighting. Surprise: once, last boss only, bullets cleared first.

**12 Desktop Screensaver** 3/4/5/3 = 15
See: after 20 s idle, faces fill the desktop. Do: move the mouse. Surprise: she plays while you are away.

**13 Taskbar Rain** 3/4/4/3 = 14
See: shadows, then taskbar buttons drop. Do: dodge, then use them as cover. Surprise: the shell falls apart.

**14 Typing** 4/4/4/2 = 14
See: she types SİL on the floor, letters launch one by one. Do: read the order. Surprise: words are ammunition.

**15 Loose Taskbar** (desktop) 3/3/5/3 = 14
See: after a loss one end of the taskbar drops, she nails it back. Do: nothing. Surprise: damage follows you home.

**16 Right Click** 4/2/4/3 = 13
See: her menu on an enemy, "Enlarge". Do: cut it before the click lands. Surprise: enemies have a menu.

Crop wins its tie at 15 because the set needs a third room-long change.

**Rejected:** lagged or mirrored mouse (steals control). Dragging the room or camera (the pointer is absolute, so it pushes you into bullets). Popups above bullets (hide danger). Fullscreen error, real window resize, real file names (look like a real fault). Play button that keeps escaping (only annoying). False health value (breaks trust).

## 2. Build specs

New `VirusDirector` (attach beside `RunHud.Attach()` in `GameManager.Start`) and `VirusHand` (her pointer). Shared rules:

- Timers run only while `CursorManager.CombatActive`.
- Player damage = `LevelDamage`, through `CursorManager.TakeDamage`, so shield and the 1 s invulnerability apply.
- Cuttable things test `Bullets.Distance` against `StrokeStart/End` and ignore `IsBlunt`.
- `CompleteEncounter`, death and room change call `StopAll()`: hazards become harmless at once, visuals leave in 0.3 s.
- Large warnings pulse at 2 Hz. Do not scale up `Fx.Marker`: it blinks too fast (5 Hz).

**Select and Delete** · arena beat
Trigger: any fight, L1+.

| s | |
|---|---|
| 0.0 | hand enters from nearest hedge |
| 0.4 | box starts, locked on your position |
| 1.2 | full size, holds |
| 1.5 | red fill, hurts for 0.15 |
| 1.65 | shards, hand leaves |

Warning 1.1. Box 4.5×3 (L1) to 6×3.6 (L4). L3+: a second box 0.6 later on your new position. Enemies inside take 50% of `LevelHealth` through `Around` and `TakePower`.
Art: `VirusArt.Pointer` tinted purple, `solid`.

**Pointer Swarm** · arena beat
Trigger: L2+, `Bullets.Count` under 60.

| s | |
|---|---|
| 0.0 | 8 pointers pop in on a 3-unit ring |
| 0.1 | turn inward, yellow lines to the centre |
| 0.9 | turn red, fly 9 u/s, 0.06 apart |
| 2.1 | gone, each after 6 units |

Warning 0.8. At 1.5 units from the centre the gap centre is 0.57 from a line and the hit distance is 0.29. Skip pointers outside the room. L4: second ring 0.9 later, rotated 22.5°.
Hook: `Bullets.Fire` with sprite and rotation. A waiting bullet already hurts today, so pointers must stay harmless until launch.
Art: red rimmed pointer (new, small).

**Solitaire** · arena, 5.3 s
Trigger: L1+, room without checker tiles.

| s | |
|---|---|
| 0.0 | yellow dotted path across the room |
| 0.9 | card launches, 3–4 bounces, a copy every 0.14 |
| 3.4 | card exits |
| 5.3 | last copy gone |

Copies hurt for 1.6, then fade harmlessly for 0.3. Radius 0.45, 18 copies at most. Cutting the live card ends it, turns copies into shards and pays 15 coins.
Hook: move the arc maths of `DesktopSwarm.Add` into a shared helper.
Art: white `solid` card, red border, `hansette_face`.

**Stuck at 99%** · room-long
Trigger: L1+, room with two waves, starts at wave 2.
Bar 5×0.7 at y +2.9. Starts at 40%, fills 4.2%/s, then holds at 99% for 3 s with yellow pulses. That hold is the warning.
Cut: −8%, cooldown 0.4. A cut at 99% drops it to 60%. At 0% it breaks and pays 40 coins.
At 100%: 18-bullet ring, another 0.6 later, plus one `Runt` through `Room.Reinforce`. Then it ends. No direct damage.
Art: `loading frame`, `loading bar icon`.

**Crop** · room-long
Trigger: L3+, wave 1.
Each step: 1.5 s yellow band, then the band becomes `hazard_tile`. First step at 2.5 s, then every 7 s.
Kept half-size: 7.2×3.7 → 6.1×3.1 → 5.0×2.6, L4 adds 4.4×2.4.
Band hurts once per 0.6 s. Cutting a corner handle 3 times gives one step back, once per handle.
Hook: `Room.Arena` rectangle, read by `BaseEnemyManager.InBounds` and `Room.FindSpot`. Without this, enemies stand in the cropped area.
Art: `hazard_warn`, `hazard_tile`, `solid` handles.

**Blue Room** · room-long
Trigger: L2+, whole fight. First 0.6 s: blue sweeps in column by column, no hazards for 2.5 s.
Five text lanes, 1.5 apart, 1.1 high. Every 3 s she selects 2 lanes (L4: 3): 0.9 yellow, 0.5 red. Two free lanes always touch each other. One hit per activation.
Hedges, HUD and pointer stay normal. No real Windows wording. The red bullets have a white rim and read well on #1B2F8C.
End: blue breaks into shards.
Hook: overlay on the Background layer above `RoomDecay`, world TMP text.

**Into the Photo** · desktop
Trigger: Play pressed.

| s | |
|---|---|
| 0.0 | button press, photo jumps |
| 0.1 | windows, icons, trails fly in, nearest first |
| 0.6 | photo grows to fill |
| 0.9 | load; the arena opens from the photo's white rim in 0.4 |

Full version once per session, then 0.45 s. A click skips. The rim must be gone before `InTransition` ends.
Hook: `RecoveryDesktop.Launcher` around `LoadSavedLevel`. Art: existing photo and windows.

**Her Hand on the Desktop** · desktop
Trigger: 4 s after arrival, once per visit.

| s | |
|---|---|
| 0.0 | hand enters |
| 0.8 | grabs the launcher title |
| 1.1 | drags it 220 px over 1.2, window leans behind |
| 2.3 | lets go, wanders off by 6.0 |

If your pointer is over the launcher she drops it at once: a button never moves under you. Swiping her pays 10 coins, only once per finished run.
Hook: `RecoveryDesktop._view`; share the class with the arena hand.

**Tuning block:** `EventQuiet[4]`, `EventWarn`, `SelectSize`, `SelectEnemyShare`, `SwarmCount/Radius/Speed`, `CardCopyLife`, `InstallStart/Fill/Cut/Hold`, `CropSizes[]`, `CropEvery`, `LaneEvery/Warn/On`, `HandDelay`.

## 3. Pacing

| | L1 | L2 | L3 | L4 |
|---|---|---|---|---|
| Quiet between beats, s | 8 | 7 | 5.5 | 4.5 |
| Beats per room, max | 1 | 2 | 3 | 4 |
| Room-long rooms, max | 1 | 2 | 3 | 4 |
| Beat during a room-long event | no | no | yes | yes |

- **Room:** nothing in the first 2.5 s of a wave or 2 s after the player is hit. Pressure peaks in the last wave. After clear, 3 s of real silence.
- **Level:** calm, pressed, peak, calm. Never two room-long rooms in a row, none in Start or Card rooms.
- **Boss:** no director events. Her hand only watches.
- **Game:** L1 introduces, L2 adds, L3 overlaps, L4 uses the doubled versions.
- **Gate:** no start above 70 live bullets. Quiet doubles under 25% health.
- **No repeat:** shuffle bag; a beat cannot return until two others have played. The first event of a run differs from the last run's.
- **Room choice:** the director picks before `RoomLayout.Build`, so Crop, Blue Room and Solitaire can ask for a shape without checker tiles.

**Learning:** new events per level: L1 Select, Solitaire, 99%. L2 Swarm, Blue Room. L3 Crop. L4 none, only doubles. First showing: alone, two enemies at most, warnings ×1.5, half damage. No tutorial text. If the same event hits twice, Hansette says one line that gives it away.

**"Screen shake" off removes:** camera shake, `Glitch.Kick` tearing, trembling, HUD jitter, sweeps and flights (replaced by a 0.2 s fade). It keeps every hazard, warning and timing.

**Photosensitivity:** no more than 3 flashes per second over any 25% of the screen. The director owns one shared limit: large area changes at least 0.4 s apart. No large red blinking; red areas switch on once and off once.

## 4. Always present

1. **Her hand waits outside the hedge** and follows your height 1 s late. She taps the hedge before an event.
2. **The floor notices you.** Stand still for 2 s and it rots under you (`RoomDecay.Break`, radius 0.8). No damage.
3. **The HUD fidgets** every 12–20 s for 0.8 s: the enemy counter says 99, or the virus label changes name. Never health, coins or boss bar.
4. **A shiver crosses the room** every 5 s: enemies and hedge twitch in a left-to-right wave.
5. **Hansette comments** through the existing `RunHud.Say` limit.
6. **Desktop:** an icon is renamed, the clock runs backwards for a second, the newest window trembles.

Items 1–4 stop for 3 s after a clear.

## 5. Lines

| Key | Turkish | English |
|---|---|---|
| `hans.select` | Seçtim. Siliyorum. | Selected. Deleting. |
| `hans.selectHint` | Kutunun dışına çıkma sakın. | Don't you dare leave the box. |
| `hans.swarm` | Hangisi sensin? | Which one is you? |
| `hans.solitaire` | Bu oyunu hep ben kazanırım. | I always win this one. |
| `event.install` | Hansette yükleniyor: %{0} | Installing Hansette: {0}% |
| `hans.stuck` | Hep burada takılıyor. | It always hangs here. |
| `hans.crop` | Fazlalıkları kırpıyorum. | Just cropping out the extras. |
| `event.blue` | Bir şeyi bozdum. Hangisiydi? | I broke something. Which one was it? |
| `event.blueLine` | çimen.dll eksik | grass.dll is missing |
| `hans.idle` | Kıpırdasana. Gittin sandım. | Move. I thought you'd left. |
| `hans.grab` | Şunu şöyle alayım. | Let me just move this. |
| `hans.handCut` | Elime vurdun! | You hit my hand! |

## OPEN QUESTIONS

1. **Do single objects count under D009?** (a) Only nested or repeated windows are banned; bar and cards are fine (recommended). (b) No interface objects in the map: drops 99% and Crop. (c) Leave open.
2. **How much may she hurt her own side?** (a) 50% of level health (recommended): clever play is rewarded. (b) None: simpler, harder. (c) Leave open.
3. **Rename "Screen shake" to "Reduce motion"?** (a) Yes, it now covers more (recommended). (b) Keep one name. (c) Two settings: more control, more work. (d) Leave open.
4. **New sounds?** Her hand, the selection and the stuck bar need three short sounds; none exist. (a) Make three (recommended). (b) Reuse current clips: weaker cues. (c) Leave open.
