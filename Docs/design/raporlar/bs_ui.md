# Cursed Cursor: UI brainstorm (ui-ux-artist)

Mode: BRIEF / İLHAM. PC roguelite, mouse, 1920x1080, stage: direction before production.
Who, where, why: a player holding a mouse who is either (a) dodging bullets and can spare a glance, or (b) paused/on the desktop and making one decision.
Thresholds: XAG 101 text body height 18 px at PC 1080p; XAG 102 contrast 4.5:1 for text, 3:1 for large text (36 px+ on PC) and non-text UI.

Greybox renders of the picks, built from the real XP sprites, the HUD font (DejaVu Sans Condensed Bold) and the real Turkish strings:
- SCRATCH/ui_tmp/m_cards4.png, m_cards3.png (card window, 4 and 3 cards)
- SCRATCH/ui_tmp/m_hud1.png, m_hud3.png (boss bar, meter, speech on grass and on sv3 noise)
- SCRATCH/ui_tmp/m_desk.png (launcher + shop)
(SCRATCH = C:/Users/vyxnyv/AppData/Local/Temp/claude/s/022962577802/scratchpad)
Blue circles are icon placeholders. NO ICON HAS BEEN DRAWN. "Measured" = sprite pixels, colour codes or these renders, not the running game.

---
## 0. Findings that change the plan

1. **Two hands exist in the original art; the brief merges them.** Heads: thick uneven black line, flat fill. `recycle bin`, `uyari icon`, `notepad icon`, `msn icon`: NO black outline. They have a soft two-tone gradient, a lighter hand-painted rim, a darker side plane and an offset solid shadow. Card icons follow the second hand, arena enemies the first. A black-outlined card icon would look foreign beside the recycle bin. `upgrade hans.png` is the one icon with a black line (its arrow).
2. **Card cost text is red on pink today** (#972335 on #FFECE6). Contrast is fine (7.05:1) but it breaks "red = damage only". Move cost to Hansette purple.
3. **"İzin verme" is ambiguous in Turkish**: "don't permit" and "the act of permitting". On the decline button that can cause the opposite click. Use "Hayır, izin yok" (it also sets up her line "İzin yok mu? Neyse, pencereden girerim.").
4. **Boss bar and objective strip overlap.** From code at 16:9: the strip covers y 18-76, the boss bar y 65-127, both centred. About 11 px collide.
5. **Launcher covers the desktop's second icon column.** From code it spans x 130-990; that column sits near x 250.
6. **Hansette's drawing holds a real branded juice carton.** Use only a head crop. In the 2000 px file: x 850-1240, y 165-540. My mock's looser crop still caught a red sliver of the carton at the lower left.
7. **Three original sprites fail with white text** (section 8): blue clock bar 3.48, pink clock bar 3.91, inactive tab 3.78. The score sits on the clock bar.
8. `card_Night.png` has no matching card in the code (11 cards in the enum). Do not redraw it.
9. The live pixel sprites are still wired through `VirusArt.Get("card_"+name)`. Keeping file names means the swap needs no code.

---
## 1. Card choice window

Task: compare 3 (or 4) powers, see each price, pick one. Game is paused.

| Option | Plus | Cost |
|---|---|---|
| **A. Mini XP windows**: every card is its own small window, name in its title bar | Most XP; title bar gives the name a guaranteed place; reuses the frame | Wide: 4 cards fill 1824 px |
| B. Installer list: radio rows left, one detail pane right | Any text length fits | Hides 2 of 3 choices; needs two clicks |
| C. Files in a folder, details in a tooltip | Very desktop | Price is hidden until hover: unfair |

**Pick: A.** Power and price visible for all cards at once, no hover needed.

Layout:
- Dim: flat #040A26 at 72%. Window: y 72, h 930, width = n*420 + (n-1)*24 + 72. 3 cards 1380, 4 cards 1824. Card width never changes.
- Title bar 60: msn butterfly 42 + "HANSETTE.exe - Erişim isteği" 32 px. No X here: the decline button is the exit.
- Heading 40 px left; "Virüs 2,25" 32 px right. On hover it becomes "2,25 > 2,50": the code adds 0.25 per card, today shown nowhere at the decision.
- Card 420x660, gap 24. Title bar 60, name 32 px. Icon 160 at card y 80. Effect 30 px at y 262, width 372, up to 4 lines, LEFT aligned. Cost panel y 436-648.
- Cost panel: Hansette face 48 + "Hansette de alır:" 26 px, then cost 28 px, up to 3 lines.
- Footer: decline 300x68 left, "Kartları yenile (1)" 380x68 right. Neither moves when the other is missing.

Turkish fit, measured for all 11 cards: longest name "Değişiklikleri İzle" = 282 of 380 px at 32 px. Effects: at most 3 lines, 4 with +30% text. Costs: at most 2 lines, 3 with +30%. No auto-shrink needed; wrap instead.

States:
- Normal. Hover/focus: card rises 8 px + 6 px border. Orange alone is 1.89:1 on the paper, so the ring is **orange #F0A028 with a 3 px navy #13264E line outside it** (13.06 and 6.90). Ring corners follow the frame radius (the mock's square corners are wrong).
- Pressed: drops back 8 px, `xp button pressed` tone.
- Chosen: the blue frame flips to `ds_mini frame` (purple), Hansette's face hops, other cards fall away. This is the signature moment: she takes the window.
- Input lock for the first 0.45 s (already in code): show it, cards still landing.
- Reroll used up: button hidden. Keyboard/gamepad: left/right, then down to footer.

Reuse: `mini frame` (cards), `literally bos frame` (window), `ds_mini frame` (chosen), `xp button` + hover/pressed/disabled, `msn icon`, `uwu hans anime` head crop.

---
## 2. The 11 card icons

Hand rules, read off the originals at full size:
- 1024 canvas, object fills 88-92%, bottom-heavy, 2-6 degree lean, slightly wrong perspective.
- 2 tones per plane plus one darker side plane. Lighter 10-14 px rim on the lit edge, wobbling in width. No black outline.
- Offset solid shadow lower right in dark navy #0B1147 (as in `uyari icon`), about 4% of width. No glow, no blurred halo.
- One symbol at most, white-edged like the recycle arrows.
- At 44 px, 1 px = 23 px of a 1024 canvas: any essential stroke is at least 70 px wide, any gap at least 50 px.
- No red (damage). No letters (localisation).

| Card | Options considered | PICK: one metaphor | Silhouette | Main colour |
|---|---|---|---|---|
| Copy / Kopyala | two pages; rubber stamp; twin cursors | Two overlapping sheets, front one solid, back one see-through like the notepad cover | stepped double rectangle | pale blue + white |
| Quarantine / Karantina | padlock; hazard tape; glass jar | Upturned **glass jar** over a sulking purple bug. Same glass as the recycle bin. Padlock rejected: it is the Lock enemy | tall dome on flat base | clear cyan, purple dot |
| Shield / Geri Al | shield; U-turn arrow; heart | Silver **shield** with one fat white-edged U-turn arrow | pointed-bottom shield | silver, royal blue arrow |
| Fork / Çatalla | road fork; branch lines; cutlery | A real **dinner fork**, upright, outer prongs bent into arrowheads (the Turkish pun lands) | thin stem, flared top | steel, orange tips |
| Drag / Sürükle | chevrons; window trail; hand | White cartoon **glove, closed fist**, with three thick motion strokes | round fist, tail to one side | white, navy cuff |
| Clipboard / Pano | board with page; pin board | Brown **board with a big metal clip** biting three round bullets in the friendly colour | vertical slab, clip on top | brown |
| Defrag / Birleştir | colour grid; puzzle; orbit | **Two chunky cubes** chasing each other on one thick ring | open ring, two lumps | blue + orange |
| Autosave / Otomatik Kayıt | floppy; clock; safe | **Floppy disk**, square-on, round clock where the label goes | solid square, one cut corner | dark royal blue |
| Track / Değişiklikleri İzle | footprints; graph; pencil | Fat **pencil**, diagonal, leaving a thick wavy line | long diagonal | yellow, pink eraser |
| Recycle / Geri Dönüşüm | arrows; bin; apple core | The artist's own **`recycle bin.png`**, untouched | open bucket | light blue, green arrows |
| Zip / Sıkıştır | clamp; folder; zip bomb | Bulging **folder with a big zipper, its pull a lit fuse** (zip bomb = enemies explode) | fat pinched folder | manila, orange spark |

Risky pairs and what separates them: Copy/Clipboard (stepped vs clip; pale vs brown), Quarantine/Recycle (dome closed on top vs bucket open on top), Fork/Track (upright vs diagonal; steel vs yellow), Shield/Autosave (point vs square).
Recycle token pickup in the arena: use crumpled paper or the two green arrows, not the bin, so card and pickup do not blur.

Tests before approval:
1. All 11 at 44 px as solid black shapes, side by side: no two filled shapes overlap more than 75% (IoU, my working threshold).
2. All 11 at 44 px on #ECE9D8 and at 160 px on white: body edge at least 3:1. The white glove and pale sheets are the likely failures; their navy shadow edge must carry them.
3. Colour-blind and grey copies: the four risky pairs still differ by shape.
4. Three new players name the object (not the power) at 44 px within 2 s; at least 9 of 11 right each.
5. Drop them on a sheet between the artist's bin, warning and notepad. If anyone can pick out the new ones, redraw.

HUD: slot 46x46, icon 44 (now 36), pitch 50, x 770-1316 for all 11. Slot #ECE9D8 also on the yellow bar. New card: slot pops once.

---
## 3. Boss bar

| Option | Plus | Cost |
|---|---|---|
| A. The title bar itself drains | Only 44 px tall | Name sits on a moving edge: contrast breaks |
| **B. Thin window**: title bar with name + goal, progress track beneath | Merges two strips, fixes the collision | 92 px tall |
| C. "Siliniyor..." copy dialog with flying pages | Funniest | Too tall for combat; keep it for the death moment |

**Pick: B**, with C's joke on the kill: the window reads "Beklenmeyen Hata silindi", then its X gets clicked.

- x 480, y 8, 960x92. Hide the objective strip during a boss: the goal moves into this title bar.
- Name 28 px left, goal 26 px right. Longest pair measured fits ("Beklenmeyen Hata" + "Gölge son hamleni tekrarlıyor").
- Track 928x30, three separate blocks of 306 with 5 px gaps (three phases, so not colour only).
- Fill #A349F5, empty #2A1440 (3.79). Recent damage: white chip, 4.35 against the fill, drains after 0.4 s. No red.
- States: enters by dropping in as an opening window; phase lost: block cracks, bar shakes 2-3 px once (respect the screen-shake toggle); invulnerable (Lock-like): track hatched, not just dimmed; dead: window closes.
- Frame per level: L1 `mini frame` (blue), L2 `ds_literally bos frame` (green, **near-black text**), L3 `ds_mini frame` (purple), L4 `ds_menu frame` (grey-blue).

---
## 4. Hansette speech box

| Option | Plus | Cost |
|---|---|---|
| **A. MSN toast from the tray corner** | Exactly how she would reach you; reuses `msn notification.png`; same on desktop and in the arena | Overlaps the lower-right play area a little |
| B. Wide bar at bottom centre (today) | Easy to notice | 860 px over the lane the player dodges in |
| C. Small window that opens near the cursor | Creepy | Hides bullets: unfair |

**Pick: A.** One component, two sizes.
- Arena 560x176 at x 1350, y 840. Desktop 600x190 at x 1300, y 824. Visible paper is about 520 / 560 wide (the sprite has a 35 px soft shadow margin).
- Face 100x104 at the paper's top left. It must cover the blurred people icon painted into the sprite. Leave 16 px to the text (the mock's gap is too tight).
- Name 26 px #0F4CBF, line 28 px #13264E, 2 lines. Longest line, 40 characters, fits in 2.
- 9-slice borders in the source: L150 T130 R130 B60, drawn at 0.5. Do not stretch the middle vertically by much; the sprite has a gradient.
- The X is painted in. On the desktop make it work (hit area at least 44x44). In the arena nobody can click it: paint it out or let a cursor sweep dismiss the toast (nice touch).
- Combat rule: fades to 35% when the cursor or a bullet is within 160 px of it. Boss lines only at phase breaks. Duration 4 s, one at a time.
- States: slide up from the tray with one overshoot; talking (face hops for 1.4 s); idle; dismissed. L3+: `ds_uwu hans anime` head crop.

---
## 5. Desktop launcher

| Option | Plus | Cost |
|---|---|---|
| A. Two equal windows (today) | All visible | Play is one beige button among seven |
| **B. Launcher in front right, shop at left, Play the only big green thing** | One obvious action, shop still one glance away | Needs one new button plate |
| C. Launcher only, shop as an icon | Cleanest | Death > upgrade > retry gains a click each loop |

**Pick: B.** On the first run (no coins yet) the shop stays closed, so it looks like C.

- Desktop icons keep x 0-190, one column. Shop x 200-940, launcher x 980-1860, toast bottom right.
- Launcher 880x700 at 980,60. Title 32 px, `hans icon` 42. Live demo 840x350. Premise 32 px, 2 lines.
- **Play 520x120, text 48 px white.** Nothing else on the desktop above the taskbar may be green or this big; Buy buttons stay beige.
- Label is always a verb. Today it says "Seviye 2" on later levels: use "Seviye 2: Gir" (avoids Turkish suffix trouble).
- `windows start bar.png` gives the right green (white on it at worst 4.95) but is painted flat at the bottom because it is a taskbar piece; mirrored into a pill it looks cut off (see m_desk.png). Redraw one plate in that green with `xp button`'s closed shape. The `start` sprites have the word painted in: not usable.
- States: hover (orange inner line, as in `xp button hover`), pressed (darker, text 2 px down), focus (selected at open, navy + orange ring), loading (label "Açılıyor...", input off). X on this window minimises to the taskbar; it must never leave the desktop without a way to play. Double-clicking the watermelon icon also opens it.

---
## 6. Upgrade.exe shop

| Option | Plus | Cost |
|---|---|---|
| **A. "Add or Remove Programs" list** | Six rows, all visible, no scrolling | Plain |
| B. Icon grid, details below | Prettier | Price needs a click |
| C. System Properties tabs | Uses the tab sprites | Hides half of six items for nothing |

**Pick: A**, character comes from drawn row icons and Hansette reacting to purchases.

- 740x844 at 200,60. Purse strip 76: coin 54 + amount 40 px #FFC61A; "Son oyun: +340" 30 px white.
- Row 696x104, pitch 112. Icon 68 | title 30 px, description 24 px (2 lines, width 384) | level pips above a 192x60 button, 28 px.
- Pips sit above the button because "Geri yükleme noktası" collided with them in my first mock.
- Pip count follows real price data (4, 4, 3, 2, 1, 1); the mock shows 4 everywhere. Pip fill lime on white is only 1.74: the 3 px navy rim is required, and filled pips get a tick.
- Row icons: `kalp` for health, `slash effect` for damage; coin, reroll arrows, clock-arrow and key drawn in the icon hand. `settıngs button` already holds a hand-drawn key for Yönetici.
- States: affordable (beige), hover, pressed, **too poor: "250 eksik"** #5A5A5A on `xp button disabled` (6.26) so it says how much is missing, just bought (pip fills, purse counts down, row blinks once), maxed ("En üst seviye" #146F42 on ice, 4.85, no button).

Reuse: `literally bos frame`, `X BUT`, four `xp button` states, `upgrade hans` (window + desktop icon). `menu frame` only if a real scroll bar is needed; it is painted in.

---
## 7. Virus level meter

| Option | Plus | Cost |
|---|---|---|
| **A. XP loading bar, five blocks, in the taskbar** | Everyone reads it as "something is installing" | Needs its own dark well |
| B. Tray icon that gets sicker | Charming | Exact level unreadable |
| C. Percentage | Precise | Dull; means nothing |

**Pick: A**, plus B as decoration: a small butterfly or face in the tray that changes per stage.

- Well 368x46 at x 1336, y 1029, #0A0014. It is needed because the bar turns from blue to yellow. "Virüs" 28 px white. Five blocks 46x32, pitch 50.
- Fill in **quarter steps** (each card = 0.25) instead of today's blinking block, so a choice is visible at once.
- Fill #B768FF: 6.29 on the well, 3.92 on empty blocks (#3A2A55).
- States: rising (new quarter flashes white once), whole block reached (bar twitches, Hansette line), full (all five shiver in place, label "Virüs dolu"). Hover on the desktop: "Virüs 2,25 / 5".
- Reuse: `loading frame.png` as the border, `loading bar icon.png` shape for the blocks (gradient-mapped to purple, not overlaid).

---
## 8. Contrast measurements

| Pair | Ratio | Verdict |
|---|---|---|
| Body #13264E on white / paper #F2F1E4 / msn blue #D3E7FA | 14.84 / 13.06 / 11.72 | pass |
| Cost #4A1470 on #EADFFB (also measured on the render) | 10.12 | pass |
| "Virüs" #4A1470 on paper | 11.37 | pass |
| White on blue title bar, text band / lower highlight stripe | 5.25 / 4.15 | pass if text stays in the upper 57% of the bar |
| White on green ds title bar | 2.65-2.88 | **fail**: use #0A0014 (6.13) |
| White on purple ds title / grey-blue ds title | 11.1 / 6.0 | pass |
| White on start-bar green (Play) | 4.95 | pass |
| White on `windows saat bar` (score) | 3.48 | **fail** under 36 px: use #0A0014 (5.90) |
| White on pink `ds_windows saat bar` | 3.91 | **fail** under 36 px: use #0A0014 (5.25) |
| White on `off tab` / `on tab` | 3.78 / 7.45 | inactive tab **fails**: use #0A0014 (5.44) |
| Sender #0F4CBF on msn blue | 5.91 | pass |
| Coin #FFC61A on #13264E | 9.43 | pass |
| Boss fill / empty; ghost / fill | 3.79; 4.35 | pass (non-text 3:1) |
| Virus fill / well; / empty | 6.29; 3.92 | pass (non-text 3:1) |

Text height on the render: card cost (28 px font) 27 px; shop description (24 px font) 23 px. Both above the 18 px PC minimum. Smallest text allowed anywhere: 24 px, desktop icon labels 22 px with their dark drop shadow (white on clouds fails without it).

Not measured: running game, real icons, colour-blind copies, aspect ratios other than 16:9, English strings, gamepad focus.

---
## 9. Shared build rules
- `mini frame` / `literally bos frame` 9-slice: L70 T122 R70 B60 in source px, drawn at 0.5 (60 px title bar) or 0.36 (44 px, boss bar). The code now stretches one frame image behind a mask and draws flat rectangles below it, which loses the painted corners.
- The paper behind a frame needs rounded lower corners (14 px) or it pokes out; seen in my first mock.
- PermissionPanel uses a 1280x720 canvas, everything else 1920x1080. Move it to 1920x1080 or sizes above must be divided by 1.5.
- Button text 28-30 px, minimum target 60 px high.
- Corruption changes frames, words and position (a window 2-6 px off, a title with "?"), never the readability of price, health or Play. Trembling: windows only, in short bursts, off with the shake toggle; text the player must read stays still.

---
## 10. I refuse approval if
1. Any card icon reads as pixel art, flat vector-pack or black-outlined sticker next to the bin, warning triangle and notepad.
2. Two icons can be confused at 44 px, or an icon needs its name to be told apart.
3. Red appears on anything that is not damage (cost text, boss bar, "too poor"). Existing exceptions: X button, `red notebook`, `upgrade hans` arrow, hearts.
4. A price or cost is hidden behind hover, or cost looks weaker than the power.
5. The decline button still says "İzin verme".
6. Play is not the first thing found in a blurred 480 px view of the desktop, or a second green button exists.
7. Any text is under 4.5:1 on the worst spot of the real screenshot, including the score on the clock bar.
8. Text is auto-shrunk to fit Turkish, cut off, or overlaps.
9. The boss bar touches the objective strip, or the toast hides a live bullet.
10. The painted people icon or the juice carton shows around Hansette's face.
11. A component arrives with only its normal state.
12. Glow, soft light blobs, colour overlays or neon tilt anywhere.
13. I only get a mockup: approval needs in-game captures at 1920x1080 for L1 grass, L3 purple, L4 white walls, with 3 and 4 cards.

## Open questions
- Cards: may the window cover the arena completely (4 cards = 1824 px), or must the room stay visible?
- Shop on return to the desktop: always open after a loss, or only when something is affordable? (I suggest the second.)
- Yönetici adds a fourth card: is four still a quick choice? That number is game design's call; I only cover its layout.
