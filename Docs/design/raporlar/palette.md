# Colour palette pass
Image: palette.png (same folder). Scripts: palette_measure.py, palette_draw.py. Nothing in the project was changed.

**Main finding: yellow means four things and violet arrives too early.** Yellow is the coin, the key, the enemy's warning line and the player's own chain and flick. Level 1 already starts about 15% violet, and level 2 ends at 76%, so levels 3 and 4 have nowhere left to go.

Measured from the source sprites, the scripts and the level 1-2 auto shots plus d1, d2, d4 and the desktop shots. **No level 3 or 4 arena frame existed**, so those levels are calculated from the floor files. Violet floors are shown at half brightness because RoomDecay.cs:54 dims them. This replaces the floor contrast table in bs_ad.md, which used the undimmed files. Items marked (P) are proposals to tune.

## 1. Master palette (24)
| Role | Colours |
|---|---|
| Ink, white rim, paper | #0A0608, #F6F6F6, #F4F4F0 |
| Danger, danger dark | #EE222B, #C3091F |
| HP heart only | #651211 |
| Player and friendly | #9FDCC3, #BAFFE2 |
| Reward | #FFD700, #D8BF0F |
| XP chrome | #034CE4, #1877FA, icon navy #000C4E |
| Inked objects | bin blue #6FAEDC, copper #A08271, manila #C9A66B (P, not sampled) |
| Virus | #A24AF4, frame #65016A |
| Hansette corrupted | #95E8E6 |
| Heads | #EAC6B6, #B6948A, #352A25 |
| Level 1 floor | #A0D428, #6FA71D |

Violet floors as displayed: L2 #4E3884 / #33227F, L3 #503786 / #1A156E, L4 #503490 / #1D1B74. They are listed apart from the 24 because they come out of the artist's textures. The artist's yellow and pink corrupted taskbar and the red garden flowers stay as they are.

## 2. Levels
| Level | Feeling | Arena share now, start to end | Target (P) |
|---|---|---|---|
| 1 | Healthy garden with a stain | Green 80 to 57%, violet 15 to 32% | Green 95%, violet 5% at start; violet up to 15% at the boss |
| 2 | Two worlds | Green 33 to 6%, violet 59 to 76% | Green 55%, violet 43%, almost no checker; green at least 35% at the end |
| 3 | Checker takes over | Not measured | Green 15%, violet 50%, checker 35% on walls and edges |
| 4 | Files missing | Not measured | No green; violet 55%, white and black NOT FOUND 40%, checker 5% |

Each level introduces one new colour family: violet, then checker, then white. The settings behind this are BaseRot (.06, .30, .52, .72), RotPerCard and CreepMax in VirusTuning. Cards and creep push a level into the next one's look, so cap the stage per level: L1 stage 1, L2 stage 1 with stage 2 only near walls, L3 stage 2, L4 stage 3 (P). Role colours never change between levels.

## 3. Ceilings for enemies
The grass is loud (saturation 81%, L* 75). The artist's heads win by being quieter (median saturation 22-32%) and having ink. Enemies should do the same.

| Floor | L* median (5-95%) | Saturation | Largest enemy fill (P) |
|---|---|---|---|
| L1 grass | 75 (61-85) | 81% | Saturation up to 35%; any lightness, ink line required |
| L2 | 28 (20-36) | 61% | Up to 35%; L* 57 or higher, or a white rim |
| L3 | 27 (13-49) | 64% | Up to 30%; L* 65 or higher, or a white rim |
| L4 | 27 (15-42) | 67% | Up to 30%; L* 65 or higher, or a white rim |

One accent may go to 85% saturation if it covers under 15% of the sprite. Bin blue sits at about 50%, so use it as the object and keep the head as the larger area. Only red may exceed these limits.

## 4. Reserved colours
- **Red:** enemy shots, armed mines, burning floor, the moment before a hit, and the HP heart. Desktop close buttons are outside the arena and stay.
- **Yellow:** coin, key and key door. Exception: the level 1 warning-sign boss, because it is the artist's own icon.
- **Violet:** virus only. Never a shot, pickup or player effect.
- **Mint:** player only.
- **White:** neutral warning, which turns red just before damage.

## 5. Remap table
| Where | Now | New |
|---|---|---|
| enemy_lock, _open | #F2BE2E, #BB8E15 | #A08271, one tone |
| enemy_popup, _warn wings | #4FB3F2, #FFC43A | #6FAEDC, #F4F4F0; warn tips #EE222B |
| enemy_popup body, all striped limbs | #D3FBB8, #B8F898 | Removed in the redraw |
| enemy_eye idle lights | #651211 | #352A25 |
| enemy_gate caps | #2E6BF0 | #034CE4 |
| enemy_bin | #CDE6FA, #8FC3EA | #6FAEDC, one tone |
| boss_error shade | #C79A00 | #D8BF0F or none |
| boss_firewall flames | #FF932B, #FFD24A | #A24AF4 when idle, #EE222B when attacking |
| boss_firewall stones | #DD9F7D, #A87356 | #A08271, one tone |
| boss_shadow | #5A2A86, #A349F5 | #65016A, #A24AF4 |
| flame_1-3 | #FF932B, #FFD24A | #EE222B, core #F6F6F6 |
| hazard_tile | #651211 | #EE222B plus a white rim around the patch |
| bullet_friend | #8FE8C4, #4FB894 | #9FDCC3, one tone |
| coin_kb shade | #C79A00 | #D8BF0F or none |
| block_folder | #E9BE4F, #C2902B | #C9A66B, one tone |
| block_hourglass sand | #E4B126 | #C9A66B |
| block_frame | #034BE3 | #034CE4 (match only) |
| MeleeEnemyManager.cs:14 and the Lv1/Lv2 enemy prefabs | #FF4040 | #EE222B |
| MeleeEnemyManager.cs:44 line end | #FFE066 | #F6F6F6 |
| Fx.cs:76, 140 warning line | #FFE600 | #F6F6F6, then #EE222B in the last third |
| RunPowers.cs:84 Fork chain line (the player's, but uses the same Fx.Line) | #FFE600 | #9FDCC3; the function needs a colour argument. Line 156 (Autosave volley aimed at the player) stays a warning |
| RunPowers.cs:143 flick | #FFE600 | #BAFFE2 |
| RunPowers.cs:39 trail end | #8FE8C4 | #9FDCC3 |
| Fx.cs:146 marker blink | #FFD700 / white | #EE222B / white if it marks damage |
| GameFeel.cs:86 blocked hit | #FFE600 | #F6F6F6 |
| CursorManager.cs:154 shards | #3CC85A | #9FDCC3 |
| SpriteEffect.cs:37 slash echo | #60F5FF | #9FDCC3 |
| ShadowArt.cs:25-26, RecoveryDesktop.cs:504-505, 551-552 | #FF0087, #00EFFF | #A24AF4, #95E8E6 |
| ShadowArt.cs:62 path | #FF3937 | #A24AF4 |
| Door.cs: key / file / card | #FFDD40 / #4DFFD4 / #C48CFF | #FFD700 / #F6F6F6 / #A24AF4 |
| Door.cs: risk / guardian | #FFAA3C / #FF877A | #C9A66B / #A24AF4; the glyph tells them apart |
| RunHud.cs:67 virus meter | #B768FF | #A24AF4 |
| IngameUIManager.cs:21 low HP | #BF0D1A | #C3091F |
| RecoveryDesktop.cs:595 tab | #FF95AD | #034CE4 |
| RoomAtmosphere.cs:64-65 | #00EAFF, #F22783 | #95E8E6, #A24AF4 |

Line numbers are as of 24 Dec, 21:30. RoomAtmosphere and Door also build pixel-grid art in code, which breaks the no-pixel rule whatever the colour.

**How to recolour:** mask the one colour area, read its lightness, then map dark, middle and light to chosen stops, for example lock: #0A0608 > #78726C > #A08271 > #EAC6B6. Keep ink, white and other parts untouched. Six previews are in palette.png. Two places currently do a flat multiply over the whole sprite and break this rule: the red warning tint in MeleeEnemyManager (70, 90) and the blunt cursor in CursorManager (140). Use a pre-made warning sprite or a gradient-map shader there.

## 6. Contrast on the four floors
Median contrast ratio.
| Colour | L1 | L2 | L3 | L4 |
|---|---|---|---|---|
| Danger #EE222B | 2.2 | 2.3 | 2.4 | 2.4 |
| Mint #9FDCC3 | 1.3 | 6.5 | 6.7 | 6.7 |
| Reward #FFD700 | 1.4 | 7.2 | 7.4 | 7.4 |
| Virus #A24AF4 | 2.2 | 2.3 | 2.4 | 2.4 |
| White | 1.8 | 9.3 | 9.6 | 9.7 |
| Ink | 10.4 | 2.0 | 1.9 | 1.9 |
| Copper #A08271 | 1.8 | 2.8 | 2.9 | 2.9 |
| Old hazard #651211 | 6.6 | 1.3 | 1.3 | 1.2 |

No role colour is safe alone on all floors. Every small object therefore needs ink plus a white rim: one of the two has a median of at least 9:1 on every floor. The old burning floor almost disappears on violet.

## 7. Colour-blind check
Simulated full deuteranopia and protanopia (Machado 2009). Numbers are colour distance, CIEDE2000; I treat under 20 as weak.
| Pair | Normal | Deutan | Protan |
|---|---|---|---|
| Danger vs friendly | 62 | 29 | 40 |
| Danger vs reward | 54 | 25 | 41 |
| Friendly vs reward | 33 | 27 | 24 |
| Danger vs grass | 68 | **15** | 35 |
| Danger vs violet floors | 44-45 | 59-61 | 46-48 |
| Friendly vs grass | 25 | 25 | 24 |
| Friendly vs violet floors | 63-65 | 58-60 | 60-62 |
| Reward vs grass | 22 | **10** | **6** |
| Danger vs copper | 24 | **16** | **18** |

Danger and friendly stay apart in every view. The weak cases are red and yellow on grass, and red beside copper. So shape has to help: enemy shot = round with a white core, friendly = pointed, coin = round with the cursor mark. The hazard needs its moving edge, and armed state must also change shape. This is a simulation, not a test with colour-blind players.
