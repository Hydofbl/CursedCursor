# Style vote: do A (artist) and B (new) come from the same hand?
Verdict: **no for the enemies and bosses, nearly for bullets and most icons.**
Chair's conflict of interest: I wrote the earlier direction ("give the desktop icons ink and dot eyes"). That advice helped cause this result. I withdraw it below. I did not read the other votes.

Method: sprites cropped to content and scaled to 1000 px on the longer side (vote_ad_measure.py). Line = median width along the outer contour. Flat = share of coloured area with no tonal change. Tones = colour bins holding over 1.5% of the area. Eye positions read by hand from cmp_chars.png. Small sprites (under 200 px) are enlarged, so their line and flat figures are less reliable. Scores are my judgement, supported by these numbers.

## What the numbers say
| | Artist's heads | New enemies | Same? |
|---|---|---|---|
| Outline, % of longer side | 1.4-2.2 | 1.3-2.1 | Yes |
| Outline variation (cv) | 0.24-0.46 | 0.39-0.56 | Close; new is a little busier |
| Tones without black | 1-4 | 3-10 | No |
| Flat area | 96-99% | 70-87% | No |
| Median saturation | 22-32 | 0-81 (popup 67, lock 81, bosses up to 100) | No |
| Eye centre, share of face width | 58-69% (turned right) | 51-56% (nearly frontal) | No |
| Eye size, w x h | 5.5-7.5 x 6-11% | 4-6 x 7-11% | Yes |
| Form shading inside the head | None | A darker right or bottom side on most | No |
| Limbs | None on any head | Arms, legs or boots on 10 of 12 enemy sprites | No |

The line was copied correctly. The construction, colour and anatomy were not. A is a turned human head with one odd feature. B is a frontal product with a face, limbs and boots: a mascot.

## Scores (4+ keep, below 4 redraw)
| Sprite | Score | Strongest reason | Redraw instruction |
|---|---|---|---|
| enemy_popup, _warn | 1 | 9-10 tones, 67% saturation, insect body | Dora's original head, unchanged. Two flat msn wings behind it, one tone each, no dots. Warn: wings open, wing tips red |
| enemy_bin, _empty, _warn | 2 | Frontal face on a shaded box with boots | Ataberk's original head sunk in the bin to the moustache; ponytail hangs over the rim. Bin one flat blue. No legs, no face on the bin |
| enemy_eye, _warn, pupil | 1 | Long striped legs, shaded grey ring, no trace of the artist's faces | Tunca's original head; one round webcam lens replaces one sunglass lens. Cable hangs where an earring would. Pupil stays a plain black oval without the white glint |
| enemy_gate, _warn, thumb | 2 | Ruled bar with boots and a frontal face block | Remove face, arms and boots. Bar in two flat tones; the thumb becomes Batuhan's original head clamped between the arrow buttons |
| enemy_lock, _open | 2 | 81% saturated yellow body with curved shade and arms | Batuhan's original head; his hoop earring becomes the shackle of a large flat padlock. Closed: padlock covers the face. Open: it swings down from the ear, face visible |
| enemy_lock_key | 3 | Gradient-like shade on ring | Flat grey, one tone; keep the red tip only while it can hurt |
| boss_error, _2, _3 | 2 | Droopy hat shape, gloss streak, sweat drops: a different cartoon | Trace the straight triangle of uyari icon.png with its offset navy edge. "!" stays the only mark; no face on the triangle. Put one original head behind the torn window in phase 3 |
| boss_firewall, _2 | 1 | 10 tones, shade on every stone, storybook castle | One flat brown wall, 6-8 uneven joints drawn as line only, no arch, no eyes in stones. Dora's head looks through a hole. Flames one tone |
| boss_shadow, _hot | 4 | Built on the artist's cursor, white rim, 95% flat | Keep. Remove the smooth mask eyes or use Hansette's own eye strokes |
| bullet, bullet_big | 4 | Line, rim and flat red fit; glint resembles the heart's | Keep. Drop the second red on the big one |
| bullet_friend | 4 | Pointed like the slash | Keep |
| mine, mine_hot | 3 | Symmetric eight-spike clip-art mine | 6-7 unequal spikes, one tone, no glint |
| coin_kb | 3 | Curved bevel shade plus glint | One flat yellow, thinner uneven rim |
| token | 3 | Crumpled-paper shading | One flat white, keep the artist's arrows |
| flame_1-3 | 3 | Emoji flame; line about 4% | Jagged slash-like tongues, one or two tones, line 2-3% |
| folder_sheet | 3 | Curl, shade and highlight on one sheet | White shape, 3 uneven strokes, nothing else |
| block_folder | 3 | Bottom bevel, 78% saturation, mirror 0.96 | One muted manila tone, dent on one side, no highlight line |
| block_frame | 3 | Diagonal glass shine is a stock habit; mirror 0.99 | Use mini frame.png proportions; empty flat paper inside |
| block_hourglass | 2 | 7 tones, glossy glass, mirror 0.96 | Four flat tones, one bent side, no glint |
| shard | 4 | Same two-tone logic as the slash | Keep |
| hazard_tile, hazard_warn | 4 | Flat, artist's checker logic, uneven edge | Keep style; colours are judged in palette.md |
| card_Recycle, shop_damage, shop_health | 5 | Artist's own files | Keep |
| card_Copy, card_Clipboard, card_Autosave, card_Zip | 4 | Soft paint and offset navy edge match uyari | Keep |
| card_Shield, shop_admin, shop_coin | 4 | Same finish; 18-22 tones against the artist's 13-18 | Keep |
| card_Fork, card_Track | 4 | Same finish, slightly more metallic | Keep |
| card_Quarantine | 3 | Stiff symmetric beetle, vector look | Use the sv3 checker shard or a head under the glass |
| card_Drag | 3 | Separately modelled fingers | Replace the glove with cursor.png dragging one window |
| card_Defrag | 3 | 27 tones, hard perspective cubes | Loose stack of loading bar blocks |
| shop_reroll, shop_restore | 3 | 21-25 tones, a small scene instead of one object | Reroll: the recycle arrows around notepad icon.png. Restore: heart with one back arrow |

The two groups differ on purpose: ink for the arena, soft paint for desktop icons. Judge each only against its own originals. Hansette crops, hedges and trails reuse original art and were not scored.

## The artist's hand, as rules
1. Outer line 1.4-2.2% of the longer side, near-black, swelling by about a third (cv 0.25-0.45).
2. At most 4 flat tones besides black. No form shadow on a head; at least 95% of the area is flat.
3. Skin, hair and clothing saturation: median 22-32%. Bright colour is a small accent, never the body.
4. Three-quarter view turned right: eye centre at 58-69% of the width, ear on the left.
5. Eyes are solid black ovals, 5.5-7.5% wide and 6-11% high, with no glint, at 33-50% of the height.
6. One asymmetric feature breaks the outline: ponytail, hoop, hair flick, glasses.
7. Heads only. No arms, legs, boots or sweat drops.
8. Expression is small and flat: a short mouth stroke, brow or moustache does the work.

## Direction: heads wearing the Windows thing
Pick: **the artist's own head pixels as the base, limbless, with one flat Windows object worn, stuck on or trapping it.** The Gate thumb and bosses follow the same rule; plain props get no face at all.

Why: the hand then matches because most of the sprite is the artist's. It also tells the story: the virus is stuffing the same people into its windows. Objects with limbs could be tuned closer in line and colour, but the anatomy would still belong to another cartoon.

Costs:
- Melee enemies use the same heads, so types can be confused. The object must change the silhouette: at least 40% of the outline (my target, test at 64 px in black).
- Four heads must serve five types plus bosses. Batuhan is used twice; change one if it confuses players.
- Work on copies. The artist should approve the use of the heads this way.

Test first: redraw enemy_lock only, place it beside Batuhan on grass, and ask the artist before making the other four.
