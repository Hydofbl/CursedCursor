# Style vote: graphic designer

**Verdict: it does not read as one product yet.** The artist is right about the enemies and two of the bosses. The card and shop icons mostly hold. Score = "same hand", 4+ = keep.

## Why (measured, both sides scaled to 400 px; script `vote_measure.py`)

| | Artist's four heads | New enemies |
|---|---|---|
| Line weight | 4.0-8.5 px | 5.7-6.3 px: **matches** |
| Colour strength of fills (saturation x value) | 0.12-0.21 | 0.26-0.61 (eye 0.04) |
| Value of fills | 0.48-0.71 | 0.73-0.94 |
| Separate colour areas | 1-6 | 4-18 (firewall boss 38-42) |

So the outline is not the problem. Four other things are:
1. **Colour:** the heads are muted skin and brown. The new ones use toy-box blue, yellow and orange.
2. **Weight:** each head has one big dark mass (hair, beard, glasses). The new ones are pale all over with small dark bits.
3. **Shading:** the heads are flat. The new ones have a darker strip down the right side.
4. **Idea:** the heads are portraits of particular people. "Object + dot eyes + boots" is a stock mascot formula, and this is what looks like generic AI/clip-art.

## Enemies

| Sprite | Score | Strongest reason | Fix |
|---|---|---|---|
| enemy_popup / _warn | 1 | Four bright colours and 18 colour areas; reads as a children's sticker | Drop the butterfly. One of the artist's heads inside a small XP window |
| enemy_eye / _warn | 2 | Grey ring on legs has no person in it | Tunca's head; one sunglass lens becomes the webcam lens, cable from the ear |
| enemy_gate / _warn / _thumb | 1 | A UI part with boots; no face, no dark mass | Dora's head as the scrollbar thumb, hair hanging down the track, arrow buttons above and below |
| enemy_bin / _warn / _empty | 2 | Closest shape to the artist's bin, but the face is pasted on and legs are stock | Ataberk's head sticking out of the artist's own bin; no face or legs on the bin |
| enemy_lock / _open / _key | 2 | Emoji padlock; hugging arms are the most clip-art gesture in the set | Batuhan's head; his hoop earring becomes the shackle, keyhole in the beard |

## Bosses

| Sprite | Score | Strongest reason | Fix |
|---|---|---|---|
| boss_error, _2 | 2 | Glossy cone with mascot face; the artist's warning icon is a hard bevelled triangle | Use the artist's `uyari icon` shape, flat yellow, no gloss, no curled tip; keep the window stack, cut the loose shards |
| boss_error_3 | 1 | Without the windows only an emoji with sweat drops is left (strongest colour of all, 0.83) | Same triangle, broken frame still hanging on it; remove the drops |
| boss_shadow, _hot | 4 | Built on the artist's own cursor, so shape and white rim match | Keep. Drop the square crumbs or make them slash shards |
| boss_firewall, _2 | 2 | 38-42 colour areas; every brick is shaded, the heads have 1-6 | One flat dark wall mass, 6-8 brick marks, two flat flame colours; keep the checker hedge |

## Props

| Sprite | Score | Strongest reason | Fix |
|---|---|---|---|
| mine | 4 | Dark mass, few areas, white rim like the cursor | Keep |
| flame_1..3 | 2 | It is the fire emoji: orange with a yellow core | Cut it with the sharp, split points of the artist's slash; two flat tones |
| block_folder | 3 | Line is right, but shine, fold and dashes are stock-icon detail | Flatten to two tones, remove shine and dashes, tilt it off square |

## Card and shop icons (compared with the artist's Windows icons, not the heads)

| Sprite | Score | Strongest reason | Fix |
|---|---|---|---|
| Copy | 4 | Same soft bevel and navy offset edge as `uyari icon` | Keep |
| Drag | 4 | Same edge, real window content | Keep; simplify the fingers |
| Clipboard | 4 | Sits next to the notepad well | Keep |
| Zip | 4 | Same edge, clear idea | Keep; the spark star is stock, make it a slash shard |
| Autosave | 4 | XP blue, same edge | Keep |
| Recycle, shop_damage, shop_health | 5 | The artist's own art, reused | Keep |
| shop_admin | 4 | Same bevel and edge | Keep |
| shop_coin | 4 | Same bevel and edge | Keep, but the purse uses `coin_kb` with an ink line: one coin only |
| shop_restore | 4 | XP hill makes it belong to this desktop | Keep |
| Quarantine | 3 | Ladybird is stock and too detailed | Put the artist's watermelon icon under the glass |
| Shield | 3 | Generic antivirus-logo shield | Use the four XP colours or a dent; drop the smooth arrow |
| Fork | 3 | A dinner fork is unrelated to anything else here | Fork the artist's cursor into two points |
| Defrag | 3 | Cubes and ring look like a stock logo | A row of defrag blocks, some out of place |
| Track | 3 | Stock pencil and wave | The artist's cursor leaving the wave |
| shop_reroll | 3 | Generic refresh arrow | The artist's two green recycle arrows around the card |

## Vote for the five enemies

**The artist's own human heads fused with, or wearing, the Windows thing.** No boots, no striped limbs, no dot-eye faces on objects.

- It is the only option that puts the artist's hand at the centre of every enemy. Limbless objects would be second: cleaner, but still a second style. Faces with limbs is last.
- There are four heads and five enemies. The pop-up solves this: it can show **any** of the four, so every pop-up differs. That also gives the surprise and crowding the game wants.
- Rule: the head takes at least 60% of the sprite, and one Windows part per enemy. Windows part flat, colour strength under about 0.3; red only for the warning state.

## Open points
- The heads look like real people. The artist should confirm that those people are fine with being fused with objects.
- The best result would be the artist drawing or correcting the join lines.
- Judged from still images on the level 1 grass only: not in motion, not at game size, not on levels 2-4. The heads' own level 2-4 versions exist and should be reused.
- Scores are my eye; the numbers explain them, they do not set them.
