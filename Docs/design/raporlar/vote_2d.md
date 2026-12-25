# Style vote: 2d-digital-art

The artist is right. My earlier "approve" on props and bosses checked line variation and contrast. It did not check colour, tone count or amount of detail, and that is where the hand breaks.

## Measurements
Script: `bs2d/vote_meas.py`. Every sprite scaled to a 420 px mean bounding box. Same method for A and B, so compare within this table only (the line figures are lower than in bs_2d.md, which used another method).

| | Line median % | Line CV | Flat tones (>=1.5% of fill) | Separate colour patches | Mean value | Vivid fill (sat > .6 and value > .5) |
|---|---|---|---|---|---|---|
| Artist's 4 heads | 1.33-1.90 | .24-.38 | **2-4** | **4-7** | **.49-.72** | **0%** |
| Slash | 1.43 | .40 | 4 | 9 | .82 | 0% |
| 5 enemies, normal pose | 1.52-1.90 | .36-.44 | 4-6 | 6-24 | .76-.96 | 0-65% |
| Error boss, 3 phases | .95-1.33 | .37-.52 | 5-6 | 28-38 | .90-.94 | 42-93% |
| Firewall, 2 phases | .95-1.05 | .58-.68 | 8 | 84-98 | .82-.83 | 43-56% |
| Shadow boss | 1.90 | .64 | 3 | 21 | .65 | 92% |

- **Line is not the main problem.** Enemy weight and variation sit in or near the artist's range. By eye the difference is intent: the artist swells at a jaw, tapers off a hair tip, lifts and overshoots. Ours swells at random along a closed ring.
- **Colour is.** No head has any vivid fill. Most new sprites are 40-90% vivid, and about .2 lighter.
- **Shade and shine.** Heads have no shade step and no highlight. Ours have a darker band on the right and bottom, often a white leaf as well. That is the "clip art" look.
- **Detail.** Heads are 4-7 big patches. Ours reach 98.
- **Shape.** Heads are lopsided and specific to one person. Ours are symmetrical icons with a stock face.

Caveats: patch counts are after colour quantising. Lines on small sprites measure thick (3-5%) because the sprites are small; that is needed for legibility and I did not mark it down. Checker cells inflate the patch and vivid figures of the shadow and phase-2 bosses.

## Scores: arena (4+ = keep)

| Sprite | Score | Strongest reason | Redraw instruction |
|---|---|---|---|
| enemy_popup, _warn | 2 | Vivid fill 58% / 81%; heads 0% | Drop the butterfly body and 12 spots. A head with two plain wings, one flat muted colour each |
| enemy_eye, _warn | 2 | No face, so nothing of the artist's subject; mechanical rings | Put the webcam on a head, over one eye. One flat grey, no shade crescent |
| enemy_gate, _warn, _thumb | 1 | Interface strip, 45% saturated blue, no character | Head squeezed between two scroll-bar buttons. Buttons in one dull blue |
| enemy_bin, _warn, _empty | 3 | Nearest enemy: flat, lopsided, deadpan; but 24 patches and a shade band | Head wearing the bin. Remove the band; three mines become one black mass |
| enemy_lock, _open, _key | 2 | 65% vivid yellow, near-symmetrical, mascot arms | Shackle over a head, lock at the chin. Ochre, no shade, no arms |
| boss_error, _2, _3 | 2 | #FFD700 with a gloss leaf; 28-38 patches | One window, one tilt. Triangle leaning, muted yellow, no gloss, no chips |
| boss_shadow, _hot | 4 | Traced from the artist's cursor | Keep. Remove loose cubes; checker in one area only |
| boss_firewall, _2 | 1 | 84-98 patches, 8 tones; every brick shaded and rounded | One wall mass, 5-6 bricks marked by a few open strokes, two flat tones, one flame shape |
| bullet, _big | 3 | White leaf highlight | Flat red, no leaf. Keep the red for damage |
| bullet_friend | 3 | 23 patches in a tiny sprite | One flat fill plus the ink |
| mine, mine_hot | 3 | Highlight and even spikes | Uneven spikes, solid black, one red dot when hot |
| coin_kb | 2 | Gloss arc plus shade crescent on #FFD700: stock coin | Lopsided disc, dull ochre, arrow only |
| token | 3 | Shade corner and crease lines | White shape and green arrows only |
| shard | 4 | Same straight two-tone facet as the slash | Keep |
| flame_1-3 | 2 | 98% vivid; standard two-tone emoji flame | One flat dull orange, two or three sharp hooks like the slash |
| block_folder | 2 | 78% vivid, 18 patches, gloss line, fake creases | Two flat tones, one paper, no creases |
| folder_sheet | 3 | Shade wedge and corner fold | Flat paper, three strokes |
| block_frame | 2 | Glass glare: a stock window | Remove glare, one crooked frame, dull blue |
| block_hourglass | 2 | 25 patches; symmetrical, lathe-turned | Lean it; frame, glass and sand only |
| hazard_tile, _warn | 4 | Flat, matches the artist's own hard-cut checker | Keep |

ground_shadow is a translucent layer with no drawing in it: not scored.

## Scores: card icons
Judged by eye from cmp_ui.png, not measured. The right comparison is the artist's airbrush hand (bin, notepad, warning sign), not the heads.

| Icon | Score | Strongest reason | Redraw instruction |
|---|---|---|---|
| Copy | 4 | Closest to the notepad | Keep; soften the navy side |
| Defrag | 3 | Clean geometric cubes | Skew the cubes, vary the arrow width |
| Clipboard | 3 | Even bevel round every part | One soft gradient per part, no rim bevel |
| Quarantine | 3 | Too many small parts (glass, bug, base, knob) | Bigger, simpler bug; drop the second reflection |
| Shield | 3 | Perfect symmetry, stock bevel | Tilt it like the notepad; one gradient |
| Fork | 3 | Thick navy side dominates a thin object | Halve the shadow, fatten the tines |
| Zip | 3 | Folder, zip and fuse compete | Drop the spark or the zip |
| Drag | 2 | Glove hand belongs to neither of the artist's hands | Replace it with the artist's cursor |

Shared fault: the thick navy side is on all eight. In the originals shown only the warning sign has it that strongly.

## Vote on the enemies
**The artist's own heads, fused with or wearing the Windows thing.**

1. It is the only option that starts at the right hand. The other two still ask us to imitate it, and we have just failed at that.
2. The faces are what is specific to this game. A padlock with arms exists in every asset store.
3. It gives the virus a story: it has infected the people.

Rules:
- Copy the head file; never edit the original. Leave the face and its line as drawn. Target: at least 70% of the visible area is the artist's drawing.
- One Windows object per head, at most two flat muted colours, no shade, no highlight, line taken from the head's own weight.
- The object must break the silhouette and carry the attack signal: wings, webcam, buttons, bin, shackle.
- No arms, legs or boots. Motion comes from tilting and squashing the head and moving the object.

Open points for the artist:
- These heads look like real people. Are they fine with them being infected and killed as enemies?
- There are four heads for five enemy types. Reuse one, or the artist draws a fifth?
- Best result: the artist inks the five objects. Ours would be placeholders.

Second choice: limbless objects, muted and unshaded. Reject: objects with faces and limbs.

## Order of work
1. One test: a single head with a single object, next to the four originals, on grass. The artist says yes or no before anything else is drawn.
2. Then enemies, firewall, error boss, props.

Not checked: the game in motion, and sprite sizes in Unity.
