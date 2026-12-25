# Cursed Cursor: art direction for the new assets
Mode: ART BIBLE (one-page core) · indie 2D roguelite · new asset set, pre-production
Decision: go with direction A, "Ink on Windows". Build a pilot of five assets first (bullet, Spammer, Lock, one card icon, L1 boss) and pass the checklist in an arena frame before drawing the rest.

Seen: orig_a, orig_b, game.png (levels 1-3, desktop + arena, HUD on), virus_sheet.png, 30 originals as close-ups.
Measured: palette, outline width, checker cell and coverage, contrast on all floors and walls, bullet test render (bs_ad_bullets.png).
Not measured: motion, colour-blind simulation, anything in Unity. Numbers marked (P) are my proposals to tune, not facts from the art.

## 1. The style split
| Family | Files | How it is made | Where it may live |
|---|---|---|---|
| A. Ink cartoon | 4 heads, slash, iron heart (heart partly: no black line) | Near-black uneven line, flat fills, dot eyes | Everything that acts in the arena |
| B. Painted garden | hedges, grass | Dabs, no line | Ground and walls only |
| C. XP chrome | frames, buttons, taskbar | Ruled edges, small vertical gradient, no black line | Desktop, HUD, menus |
| D. Soft icons | bin, warning, butterfly, melon, notepad, speaker | Airbrushed volume, no black line | Desktop; in the arena only after inking |
| E. Hansette | uwu hans / ds_uwu hans | Rendered anime | Her alone |
| F. Photo | IMG_0022 | Photograph | Its own window, untouched |
| G. Corruption | noise, checker, NOT FOUND, inversion, pixelation | An operation on finished art | On top of A-E |

Three corrections to the brief:
- **The heads have no shading at all.** They are line plus flat fills. The "one simple shade" comes from slash effect.png. So small things get zero shades and large things at most one.
- **Pixels do exist in the originals:** the sv4 heads are pixelated with a white edge, and the Messenger portrait is pixel art. Pixelation is therefore a stage-4 symptom. It is never a way to draw a new asset. That is why the rejected sheet looks foreign even though its subjects are right.
- **Hansette's corrupted version is a colour inversion** (white dress to black, red tie to cyan). That is the artist's own rule for "the virus version of someone" and we can reuse it.

## 2. The one rule
**If it can hit you, block you or be cut, it wears the black ink line. If it is Windows, it does not. The virus never draws anything; it only damages art that was finished first.**

This gives the split a meaning: ink = alive, chrome = system, paint = place. A recycle bin on the desktop is an icon. The same bin with an ink line and two dot eyes is an enemy.

## 3. Which asset belongs where
- **A, ink:** bullets, mine, Spammer, Eye, Gate, Miner, Lock, L1-L3 bosses, window obstacle, folder, hazard edge, coin, token.
- **C, chrome:** card window, boss bar, speech box, launcher, Upgrade.exe.
- **Cards, D + one inked symbol:** `upgrade hans.png` already does exactly this (soft melon + arrow with a thick black line). It is the template for all 11 icons.
- **E:** L4 boss. Do not ink her; her finish marks her as the outsider.

## 4. How far the virus may go
Measured coverage: sv2 heads are 14-18% checker. sv3 heads are uneven: two at 16-17%, two at 43-44%.

| Level | Corruption on an actor | Room | Must stay intact |
|---|---|---|---|
| 1 clean | 0% | Clean | All |
| 2 sv2 | Up to 18% checker, light grain | Grain and violet hedges | Full outline, both eyes |
| 3 sv3 | Up to 45% checker; parts may go missing | Checker hedges | Eyes or signature part, plus 60% of outline (P) |
| 4 sv4 | One operation per actor: pixelate, or missing-file card | White NOT FOUND walls | Silhouette, white edge |

Never corrupted at any level: bullets, mine warning, hazard border, player cursor, coin/token, HP number, card text, button labels.
Budget rule: when the floor gets louder, actors get simpler. The sv3 floor has the highest local lightness variation of the floors (L* std 14.4; grass 9.8). Level 3 may break shapes, level 4 breaks files, but attack signals look the same in every level.

**Bullet evidence** (contrast ratio, median):
| Ground | Red #EE222B | White | Black |
|---|---|---|---|
| Grass | 2.2 | 1.8 | 10.3 |
| sv2 / sv3 / sv4 floor | 1.5 / 1.7 / 1.7 | 5.9 / 6.2 / 6.4 | 3.1 / 3.0 / 2.9 |
| sv4 white wall | 4.0 | 1.0 | 18.8 |

Red alone fails on purple. Black carries grass and white walls, white carries purple, so an enemy bullet needs both: white rim, black line, red body, white core. The cursor already has a white rim, so this is not foreign. In the test render it held on every floor. Over the NOT FOUND lettering it is weakest because letters imitate rings: bullets should die at the wall edge.

## 5. Three directions
**A. Ink on Windows.** Take the artist's desktop icons, give them the heads' line and dot eyes, let them walk into the garden.
Gain: most reuse, clear meaning, best readability, feasible in SVG. Cost: soft icons need flattening before inking, and code-made lines go mechanical unless each path is shaped by hand. Faces on objects can turn cute or generic.

**B. Broken collage.** Everything is cut from existing sprites: sliced frames, half heads, checker holes.
Gain: fastest, most "virus", nearly all original pixels. Cost: silhouettes blur in a swarm, line widths clash when parts are rescaled, and level 1 already looks broken, so corruption has nowhere to go.

**C. Real XP invasion.** Enemies stay glossy XP objects with no ink.
Gain: strongest nostalgia, files used almost as they are. Cost: gradients are what code draws worst and closest to the clichés the user banned. Beside the ink heads it splits the arena into two games.

**Pick: A.** It is the only one where new and old enemies can share a room, and it leaves corruption room to grow. B's cutting is allowed only as the level 3-4 operation.

---
# STYLE SHEET (one page)
**Shape.** Soft, slightly lopsided blobs with one odd feature (ear, earring, ponytail). Ruled geometry only for frame parts. Each enemy has one signature shape readable in solid black at 64 px. Faces: two solid black ovals, small mouth, deadpan. No angry brows, fangs or glowing eyes.

**Line.** Colour #0A0608. Head outline measured about 1.5-2.2% of head height (median), swelling to roughly 3%: about 3 px in game. Use a constant world width: 3 px for enemies and bullets, 5 px for bosses (P), varying by about a third either way along the path. Interior lines thinner than the outer line. Round ends, small overshoots, no uniform `stroke`: draw the line as a filled shape. Export at 1024 px: outer line about 19 px on a 1.5u enemy, 15 px on a 3.2u boss.

**Fill.** Flat. Up to 0.6u: no shade. 1.5u and above: at most one hard-edged shade. No blur, gradient, glow or transparency on family A.

**Palette (sampled).**
| Role | Hex |
|---|---|
| Ink / white rim | #0A0608 (between the heads' #020101 and #121110) / #F6F6F6 |
| Damage, arena-exclusive | #EE222B, dark #651211 |
| Player and friendly | #9FDCC3, light #BAFFE2 |
| Corruption | #A24AF4 + #000000 |
| Corrupted frame | #65016A |
| Frame blue | #034CE4, #1877FA |
| Paper and panel | #F4F4F0 |
| Bin blue | #6FAEDC, #B9EEF9 |
| Warning yellow / navy | #FFD700, #D8BF0F / #000C4E |
| Melon | #96DE5A, #448D3A, #23243A |
| Firewall brick / mortar | #5B3525, #37271C / #A08271 |
| Missing file | #F7F7F7 + #000000 |

**Red.** In the arena, new assets use red only while something can hurt. Heads already redden as a warning in game.png, so windows do the same: the X button is grey (#9D9C9B) and turns red before firing. Existing red flowers, the HP heart and desktop X buttons stay. Firewall bricks are brown, not red.

**Friend or foe.** Enemy bullet = round, red, white core. Friendly bullet = pointed blade cut from the slash shape, mint, no core. Shape separates them without colour.

**Corruption.** Order: finish clean art, then damage it. Checker is hard-edged polygons, unrotated, flat, with the cell measured in both heads and walls: 58 px on the source file. That displays small on actors and large on walls, so use about 0.05u on actors and 0.25u on ground (P). Grain on fills and line alike. Corrupted twin of a character = inversion. No RGB split, scanlines or neon.

**Motion.** (Direction only; judge in play.)
- Idle tremble: hold 2-3 redrawn line variants at about 8 changes per second (P). Do not shake position; that lies about the hitbox.
- Attack: squash, hold, then snap with overshoot. The red signal starts before the bullet leaves.
- Corruption moves in jumps, living things move on springs. Windows drag and leave copies.
- Bullets do not tremble, blink or change size. Provide a reduced-shake setting.

**Reuse list.** Work on copies; originals stay as they are.
| New asset | Source file | What to do |
|---|---|---|
| Spammer | recycle bin.png | Flatten, ink, dot eyes; spits 12 junk bullets |
| Eye | xp volume icon.png | Cone becomes the eye; its sound waves announce the three fans |
| Gate | loading frame.png + loading bar icon.png | A progress bar with one block missing; the missing block is the gap |
| Miner | hans icon.png | Melon with dot eyes and dark stripes; white rim, because it is green on green |
| Mine | hans icon.png, small | Closed melon; splits to red flesh when armed |
| Lock | New ink drawing; key idea from settings button | Open and closed need different silhouettes, not only a new colour |
| L1 boss | mini frame.png + uyari icon.png | Triangle is the face; the "!" stays, eyes go beside it |
| L2 boss | cursor.png | Retrace at boss size and invert, as ds_uwu hans does. The player is the cursor, so the shadow is too |
| L3 boss | iron heart.png for line and colours | New brick wall, deadpan face, iron heart as its core |
| L4 boss | uwu hans anime.png, ds_uwu hans anime.png | As is; swap at phase change |
| Window obstacle | mini frame.png, ds_mini frame.png | Nine-slice, then add ink |
| Folder | New; yellow from uyari icon | Dented, inked, 3 break states |
| Hazard tile | sv3 wall checker + torn edge | Warning: checker, black line, white rim. Active: hard red flame shapes at the edge |
| Coin / token | New disc in warning yellow / arrows from recycle bin.png | Ink both |
| Card window | mini frame.png; ds_mini when corrupted | Chrome, no ink |
| Boss bar | loading frame.png + health block.png | Blocks drop off |
| Speech box | msn notification.png + msn icon.png | Butterfly stays here; its orange-red wing is too near damage red for the arena |
| Launcher, Upgrade.exe | menu frame.png, upgrade hans.png | Chrome |

**Card icons** (soft object + one inked symbol): Copy = two notepads. Quarantine = a head behind inked bars. Undo shield = heart + back arrow. Fork = one slash splitting in two. Drag = cursor + inked trail. Clipboard = notepad + clip. Defrag = loading blocks sorted. Autosave = new floppy + check mark. Track changes = red notebook + footprints of cursors. Recycle = bin. Zip = folder + zipper. Judge at the size used on the card.

**Do:** draw clean first; keep one odd feature; let blank areas stay blank; compare next to a head every time.
**Don't:** pixel-draw; use uniform strokes; mirror a half to make a whole; add faces to bullets, coins or cards; tint a sprite to corrupt it; bake text into sprites; use any person's photo as material.

---
## 6. Consistency checklist (I will score pass/fail in an arena frame, 1920x1080)
1. Beside batuhan_enemy, outline is 2-4 px on enemies and visibly uneven.
2. No gradient, blur, glow or semi-transparent pixel inside a family A sprite (edge smoothing excepted).
3. Shade count: 0 up to 0.6u, at most 1 above.
4. At 64 px in solid black, all five enemies can be named and Lock open/closed told apart.
5. Every fill colour is in the palette table or sampled from the named source file.
6. No new arena asset shows red while harmless; every damaging one does.
7. Bullet has rim, line, body, core, and reads on all four floors, both wall types and in greyscale.
8. Friendly and enemy bullets can be told apart in greyscale.
9. Checker coverage is within the level limit and the intact parts are intact.
10. Checker is unrotated, hard-edged #A24AF4 and #000000, correct cell size.
11. Reused art comes from the listed file; the original file is unchanged.
12. Chrome assets have no black ink; arena assets all do (Hansette excepted).
13. No mirrored halves, no uniform stroke, no pixel grid outside level 4.
14. Hitbox matches the silhouette and does not move with the tremble.
15. No photo altered. No text baked in. Provenance row filled.
Items 1, 4, 6, 7, 8, 14 and 15 are blockers. Any blocker failed = redo. Two or more others failed = redo.

## 7. Provenance and disclosure
SVG code written by an AI model is AI-made art, even though no image generator was used. "Drawn by code" alone would mislead. Suggested fields per asset: file, source file, method, tool, named human approver, date.
- **Original:** the artist's file, unchanged.
- **AI-assisted final:** artist's sprite, flattened, inked or cut by AI-written code.
- **AI-produced final:** new drawing with no source sprite (Lock, folder, coin, floppy, firewall).

Draft disclosure: "Characters, garden, desktop icons and Hansette were made by the team's artists. Some enemies, bosses, effects and icons were drawn or adapted with code written by an AI assistant (Claude) and approved by the team. No image generator was used. No photo was altered by AI."
The first and last sentences must be confirmed by the team; I cannot verify them from the files. Keep store page, credits and public statements identical. Some awards exclude this: the Indie Game Awards FAQ (2025 ceremony, read 17 Nov 2026) bars games containing generative-AI art. Check current store and award rules before release. This is not legal advice; ask an expert for anything binding.

## 8. Open questions for the user
1. **Photo:** in game.png level 3, cyan glitch lines cross the IMG_0022 photo, and the dark figure covers part of it in level 1. Is that acceptable under "no photo altered"? Recommended: keep damage on the frame and in front windows only.
2. **Artist consent:** has the original artist agreed to their sprites being flattened, inked and cut?
3. **Real marks:** the Windows flag, MSN butterfly and the branded carton in Hansette's hand are recognisable marks. Keep or parody? The team already has a panda version of the Windows logo.
4. **sv3 heads:** 16% on two and 44% on two. Intended, or should they match?

Evidence: bs_ad_big0.png, bs_ad_big1.png, bs_ad_bullets.png, bs_ad_measure.py, bs_ad_contrast.py, bs_ad_test.py (same folder).
