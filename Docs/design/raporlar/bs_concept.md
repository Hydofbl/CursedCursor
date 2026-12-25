# Concept brainstorm: enemies, bosses, room objects, bullets
Mode: BRIEF + requested directions · indie 2D top-down · exploration → drawing spec
Reader: whoever draws the SVGs, and whoever wires them into the game. Pass test: they can draw without guessing.
Not covered: icons, pickups and UI (outside this task).

**What I looked at:** orig_a, orig_b, game.png, virus_sheet.png, the four heads and key icons enlarged, plus the attack code (`PatternEnemy.cs`, `BossEnemy.cs`, `Bullets.cs`, `RoomLayout.cs`, read only).
**Measured:** colours, outline width, contrast, silhouette overlap. Silhouette proof: `cx_silhouettes.png`, generator `cx_sil.py` (same folder). It proves shape only. No finished art exists yet.

## 1. Family rules
1. **World idea: Hansette's limbs are inside your desktop.** The artist drew her with watermelon-striped arms and legs. Every enemy is an XP object that has grown *her* striped limbs. This ties the set together and would not fit another game.
2. **A face means it is an enemy. No face means it is an object.** Windows, folders and hazard tiles never get eyes.
3. **Faces copy the heads:** two solid black upright ovals, one small ink mouth, deadpan. No angry brows, no fangs, no glowing eyes, no zig-zag teeth. (All of those were in the rejected sheet.)
4. **The object leans** 3-8 degrees and faces slightly right, as the heads do. Nothing is perfectly symmetrical or axis-straight.
5. **The number and direction of shots are drawn on the body** before it fires.
6. **Red appears only on something that hurts, or in the warning just before it.**

### Line and fill
- Heads: median outline is about 1.6-1.9% of figure size on the two cleanest heads (Batuhan 25 px of 1305, Dora 24 px of 1535).
- 512 canvas, enemy about 450 px tall: outer line 9-10 px on average, swelling to 14-15 on the lower/outer side and thinning to 6. Inner lines 5-7 px with tapered ends.
- Boss, 1024 canvas: outer 13-16 px, inner 8-10. Do not scale an enemy's line up with the body.
- Make the line as a filled shape: outer path minus a slightly shifted inner path. A constant `stroke-width` looks like clip art.
- One flat fill plus at most one hard-edged darker shape. No gradients, blur or filters on new art.
- Artist icons that contain gradients (triangle, bin): keep the pixels, add the ink outline behind them, add ink face parts on top.

### Palette (sampled from the originals)
| Use | Hex | From |
|---|---|---|
| Ink | #000000, soft black #121110 | heads |
| Limb light / dark, L1 | #C8F8A8 / #23243A | Hansette / hans icon |
| Limb light / dark, L2+ | #FFFFFF / #380858 | corrupted Hansette |
| Damage red / dark / highlight | #E31E28 / #651211 / #EE222B | kalp |
| Player mint light / dark | #A8F8D8 / #489878 | cursor |
| Corruption | #A24AF4 + #000000 | sv3 heads |
| XP blue / light / dark | #1977FA / #126DF6 / #034BE3 | frames |
| Paper / panel | #FCFCFB / #F0F0EA | xp button |
| Bin glass, light to dark | #CDE6FA / #ABDBFF / #66A3D4 | recycle bin |
| Gold, light to dark | #F5E5BC / #E4B126 / #BB8E15 | settings button |
| Warning yellow / navy | #FFD700 / #19204E | uyari icon |
| Greys | #E0E0E0 / #969696 | slash effect |
| Browns | #DD9F7D / #886149 / #5E3524 | iron heart |
| Butterfly | #0F92DF / #077E51 / #FF932B / #FFB524 | msn icon |

### Corruption versions
Follow the artist's sv2 and sv3 heads: sv2 = grain and dulled colour. sv3 = whole *parts* replaced by checker (sv3_enemydora: purple is 21% of the pixels), with the face kept. Pick the part per enemy (below). Never overlay checker on the whole sprite.

## 2. Enemies

### Spammer (ring of 12)
- **A. Messenger butterfly.** MSN was how spam links spread. Two pairs of wings, unique outline. *Tell:* 12 wing spots, 3 per lobe = 12 bullets. Reuses `msn icon`.
- **B. Pop-up stack.** Three offset windows. *Tell:* they fan out. Reuses `mini frame`. Collides with the L1 boss and with window obstacles.
- **C. Shouting speaker.** *Tell:* cone swells. Reuses `xp volume icon`. A cone suggests one direction, but the attack is a ring.
- **Pick: A.** The only one that shows both the count and "all around". Trade-off: it stops being literally a window; pop-ups keep that job on the desktop and in Boss 1.

### Eye (3 fans of 3, aimed)
- **A. Old ball webcam** on spindly legs with a USB tail. *Tell:* lens points at you, 3 lamps light in turn = 3 fans. New drawing.
- **B. Magnifier** with an eye. *Tell:* lens tilts. Reads as "search", not "shoot".
- **C. Shutdown button**, which already looks like an eye. Reuses `off button`. It is red-orange and a rounded square, so it breaks the red rule.
- **Pick: A.** Being watched through your own webcam is the period fear that suits this virus. Long legs separate it from every head.

### Gate (wall from one side, one gap)
- **A. Scroll bar.** Tall column, arrow button each end. *Tell:* **the thumb slides to the height of the gap.** Based on the scroll bar in `menu frame`.
- **B. Loading bar** with a missing block. Reuses `loading frame`. Horizontal, but the wall is vertical, so the player must convert.
- **C. Garden gate** with a missing plank. Fits the hedges, but not XP.
- **Pick: A.** The enemy is a small map of the coming wall. Its narrow shape is also the most different.

### Miner (3 mines)
- **A. Recycle bin** that swallowed mines. *Tell:* three mines visible through the glass, pushed up to the rim. Reuses `recycle bin` whole.
- **B. Minesweeper smiley.** *Tell:* cheeks swell. Round head: loses against the friends' heads.
- **C. Notepad** tearing pages. Reuses `notepad icon`. Nothing about paper says "mine".
- **Pick: A.** Uses the artist's art almost untouched, and the count is visible inside it.

### Lock (two-arm spiral, hittable only when open)
- **A. Padlock with a key in its mouth.** *Tell:* the key turns, the shackle pops, bullets leave the two ends of the key. Key taken from `settings button`.
- **B. Chained folder.** *Tell:* chain falls. Collides with the breakable folder.
- **C. Clam lock**, body splits in half. Strong open shape, but reads as a monster mouth, near the rejected look.
- **Pick: A.** The turning key *is* the attack, and both states differ in outline.

### Silhouette check
Each shape fitted to 160 px, overlap with its closest match (IoU: 1.00 = identical):

| Shape | Closest | Overlap |
|---|---|---|
| The heads among themselves | Batuhan / Dora | 0.79 |
| Lock closed | Batuhan | 0.70 |
| Miner | Dora | 0.68 |
| Lock open | Lock closed | 0.67 |
| Spammer rest / warn | Miner / Firewall | 0.61 / 0.61 |
| Gate | Miner | 0.54 |
| Eye | Ataberk | 0.48 |

By eye on the proof sheet, all five read as separate objects. No enemy is closer to a head than two heads are to each other. **Closed lock is the weakest**: the hole inside the shackle must stay open (at least 15% of figure width). Overlap is a rough measure and ignores inner holes the eye uses.

## 3. Bosses

### L1 Error window
- **A. Cascade.** The frozen-XP smear: a window dragging a staircase of itself, warning triangle bursting through the top. Reuses `mini frame` + `uyari icon`. *Tell:* the triangle leans, puffs or drops with each attack.
- **B. Dialog with a button mouth.** Generic and close to the rejected one.
- **C. Hermit triangle** wearing a window as a shell. Charming, but the XP window becomes secondary.
- **Pick: A**, with C's idea that the triangle is the creature. The staircase is the most XP silhouette there is.

### L2 The player's shadow
- **A. The sword cursor itself**, inverted: black body, white rim, 3.2 u. Reuses `cursor.png` outline exactly. *Tell:* it swings to point along your copied stroke before it dashes.
- **B. The black figure from the desktop.** Links to the story, but it comes from the photo scene and does not say "that is me".
- **C. A hand holding the sword.** More body, muddier outline.
- **Pick: A.** The player has looked at this shape all game, so recognition needs no text.

### L3 Firewall
- **A. "Wall.PNG".** The arena's missing wall, found and on fire: hand-drawn bricks, a strip of hedge as hair, flames on top, a doorway as the mouth. Reuses the `sv3_down_door` hedge edge. *Tell:* a brick slides out where the gap will be; flames lean at you for fans.
- **B. Brick face.** Rejected already.
- **C. Browser window on fire.** Too close to Boss 1.
- **Pick: A.** Pays off the artist's own "Wall.PNG NOT FOUND!" joke. Bricks are iron-heart brown and flames orange-yellow, so red stays free for damage.

### L4 Hansette
Exists. Do not redraw. Add only an ink rim behind her if she sinks into purple rooms, and keep her limb stripes as the source for everyone else's.

Boss overlap: Error / Firewall 0.73, the closest boss pair. They never share a level. To widen the gap, raise the triangle as specified below. Shadow's closest match is 0.55.

## 4. Room objects
**Window obstacle.** A: empty XP frame, "not responding" white-out, hourglass. B: window full of static. C: photo window (no: risks the real-photo rule). **Pick A.** It says frozen and solid, and reuses `mini frame`.

**Breakable folder.** A: overstuffed manila folder, papers poking out. B: zipped folder with a strap (steals the Zip card). C: stack of notepads. **Pick A.** Bulging paper promises that it bursts. Sheets reuse `notepad icon` colours.

**Hazard tile.** A: checker with ink flame tongues that rise and fall. B: burnt hole in the grass. C: blue-screen patch. **Pick A.** Plain checker is already decoration in the sv3 walls, so **checker alone must never mean danger**; the red tongues carry it.

## 5. Bullets
Contrast against the average background colour:

| Colour | Grass #92C324 | Purple #6547B4 | White wall |
|---|---|---|---|
| Red #E31E28 | 2.2 | 1.4 | 4.4 |
| Black | 10.1 | 3.1 | 19.6 |
| White | 2.1 | 6.7 | 1.1 |

Red alone disappears on purple. Every bullet needs **white rim outside, black line, red fill**, the same trick `cursor.png` uses. One of the two lines always holds.

- **Small.** A: watermelon seed, pointing where it flies. B: plain ball. C: exclamation dot. **Pick A** (Hansette's fruit; direction becomes readable).
- **Big.** A: X button in damage red. B: larger seed. C: melon slice. **Pick A**: a rounded square cannot be mistaken for the seed.
- **Friendly.** A: classic arrow pointer in cursor mint. B: blue seed. C: small sword. **Pick A**: differs by shape as well as colour.
- **Mine.** A: Minesweeper mine. B: spiked flower. C: bomb file. **Pick A**: period-correct and instantly read.

**Code dependency:** `Bullets.cs` never rotates a bullet. The seed and arrow need rotation to velocity. Without it, use fallback: seed becomes a round ball with a highlight.

---
## 6. Drawing specification
Canvas 512x512, y down, unless noted. Point lists are smooth closed curves (Catmull-Rom) that fix *proportion*. Nudge points 3-8 px so edges are not mechanical. Export every layer at full canvas with one shared pivot, so parts line up. **[S]** = one flat shade shape.

Shared parts:
- **Eyes:** ovals 22x32 px, #000000, tilted about 5 degrees, right eye 4 px higher. Blink = a 24 px ink stroke.
- **Limb:** 24-28 px wide tube, ink outline, light fill, 5-6 uneven dark stripes *across* it like Hansette's arm. Ends in a blunt nub, no fingers.

### 6.1 Spammer, 1.5 u
| Layer (back to front) | Shape | Fill |
|---|---|---|
| wing_BL | (240,270)(150,290)(92,350)(110,430)(180,440)(236,360) | #077E51 |
| wing_BR | (272,270)(370,288)(430,340)(420,410)(350,436)(282,370) | #FFB524 |
| wing_TL | (244,250)(200,130)(110,62)(48,80)(44,170)(96,248)(180,276) | #0F92DF |
| wing_TR | (268,250)(300,110)(380,30)(456,40)(476,140)(430,232)(330,276) | #FF932B |
| spots x12 | 3 per wing, 26 px ovals along the outer edge | #F0F0EA + ink |
| spots_hot x12 | same places, 38 px | #E31E28 + ink |
| body | (256,170)(280,200)(280,360)(258,440)(236,360)(232,200) | #605CB6 |
| antennae | two 12 px curved strokes, ends (196,104) and (262,70) | ink |
| face | eyes at (246,222)(268,218), smug one-sided mouth | ink |

- Leave out the icon's red-orange #FF541D wing colour; it is too close to damage red.
- **Rest:** wings scaled to 62% width, slow flap. **Warn 0.6 s:** wings snap to 100%, spots go hot in order round the body. **Fire:** wings clap to 45%, spots vanish, regrow over the rest.
- sv3: the two lower wings become checker.

### 6.2 Eye, 1.5 u
| Layer | Shape | Fill |
|---|---|---|
| cable | (160,190)(90,230)(110,320)(60,370), 16 px, plug 44x58 at its end | #969696, plug #E0E0E0 |
| legs x3 | from (256,250) to (150,470), (248,478), (372,466) | striped limb |
| ball | oval centre (262,160), 122x118 radii | #E0E0E0, [S] #969696 lower-left crescent |
| hood | (200,58)(226,20)(290,18)(318,54) | #121110 |
| lens barrel | (350,112)(432,84)(446,208)(360,212), pivot at ball centre | #121110 |
| eye white + pupil | white oval 120x130 at (290,160), pupil 44x56 | #FCFCFB, ink |
| lid | upper half-cover, slides down | #969696 |
| lamps x3 | 20 px dots on the hood | off #651211, on #E31E28 |

- **Rest:** lid half down, bored; pupil follows the pointer by up to 26 px. **Warn 0.45 s:** lid snaps open, pupil shrinks to 50%, all 3 lamps light. **Fire:** one lamp goes out per fan.
- Barrel rotates to aim. If the target is on the left, flip the whole sprite.
- sv3: ball becomes checker, eye stays.

### 6.3 Gate, 1.7 u tall, 0.8 u wide
| Layer | Shape | Fill |
|---|---|---|
| column | (190,60)(322,54)(326,452)(186,456), rounded ends to y=24 and y=490 | #F0F0EA, [S] #ABDBFF right third |
| track | inner strip x 214-298, y 118-394 | #CDE6FA |
| button_up / button_down | rounded squares 116x84 at each end, ink triangle | #126DF6, triangle #FCFCFB |
| thumb | 216 wide, 90 tall, sticks out past both sides | #FCFCFB, three ink grip lines |
| face (rides on the thumb) | eyes at x 236 and 280, flat mouth | ink |
| spikes_L, spikes_R | 6 short red thorns down one side | #E31E28 |

- **Thumb position:** `thumbY = 256 - (gap / 3.6) * 138`. The gap value runs -2 to 2, so the thumb travels about 77 px each way and stays on the track.
- **Warn 0.9 s:** thumb shoots to the gap height, overshoots, settles in the first 0.3 s. Thorns grow above and below the thumb, never beside it, on the side the wall comes from. Eyes look the same way.
- The safe place is white and blue. The danger is red. Never colour the thumb red.
- No feet: it hops and squashes. sv3: track becomes checker.

### 6.4 Miner, 1.6 u
| Layer | Shape | Fill |
|---|---|---|
| legs x2 | (190,400)(170,440)(130,474) and (330,400)(344,440)(392,470) | striped limb |
| bin_back | back wall and rim, cut from `recycle bin.png` | original pixels |
| mines x3 | 104 px balls with 8 spikes (see 6.10) | ink |
| bin_front | front wall and arrows, cut from the same sprite, 75% opacity over the mines | original pixels |
| outline | traced around the bin: (96,150)(170,140)(300,150)(410,96)(396,250)(362,404)(170,416)(126,300) | ink |
| face | eyes at (190,236)(262,230) above the arrows, small round mouth | ink |

- Fit the original into the box; do not redraw the green arrows.
- **Rest:** mines jiggle at the bottom, half a step behind the body. **Warn 0.6 s:** bin squats to 85% height and widens to 112%, mines rise to the rim, red lamps on. **Fire:** stretches to 118%, mines leave, bin is **visibly empty**, refills over the rest.
- sv3: the glass front becomes checker, arrows stay.

### 6.5 Lock, 1.5 u
| Layer | Shape | Fill |
|---|---|---|
| shackle_closed | (166,290)(160,170)(256,96)(352,170)(346,290), 50 px tube | #E0E0E0, [S] #969696 |
| shackle_open | (352,270)(350,150)(270,60)(160,70)(110,160)(120,190), 50 px tube | same |
| body | (100,262)(256,244)(412,258)(432,360)(408,470)(256,486)(106,472)(82,360) | #E4B126, [S] #BB8E15 bottom 22%, #F5E5BC short highlight |
| arms x2 | hug the body when closed, thrown wide when open | striped limb |
| keyhole | 60 px round plus wedge at (256,372) | #121110 |
| key | bar (40,372) to (472,352), 30 px, round bow 68x80 at each end, pivot (256,372) | #F5E5BC, ink |
| face_closed | eyes squeezed to two strokes, y 316 | ink |
| face_open | wide ovals, y 316 | ink |

- **Closed:** key turned upright, reduced to a 40 px nub in the keyhole. A blocked cut gives a small shake and grey sparks, no red.
- **Warn 0.7 s:** key slides out and turns 90 degrees, body shakes. The code opens the lock when the warning *starts*, so the shackle must pop on the first frame, not the last.
- **Fire 2 s:** key turns 17 degrees per shot. Set its angle from the attack's `start` value so bullets leave the key ends, which turn red.
- **After fire 0.9 s:** still open, tongue out, dizzy. This is the free-hit window; make it funny.
- sv3: body becomes checker, shackle stays grey.

### 6.6 Boss 1, Cascade: 1024 canvas, 3.2 u (points in 512 units)
| Layer | Shape | Fill |
|---|---|---|
| ghosts x4 | copies of the front window, each 46 left and 34 down, front to back | `mini frame` title bar, body #F0F0EA, ink outline |
| front window | (250,130)(480,126)(480,400)(250,404), leaning 3 degrees | `mini frame` 9-slice + ink outline |
| crack | torn hole in the title bar where the triangle breaks through | ink jagged edge, #034BE3 |
| triangle | `uyari icon.png` untouched, apex at y=6, about 400 wide, **at least 35% of its height above the title bar** | original + ink outline |
| face | eyes each side of the "!", which becomes a long nose; tiny flat mouth under the dot | ink |

- **Rings:** triangle swells to 115%, then drops. **Fans:** leans up to 20 degrees at the player. **Walls:** the ghosts snap into a vertical stack on the side the wall comes from. **Spiral:** ghosts turn like a hand of cards.
- **Stage 2:** title bar hangs off, 2 more ghosts. **Stage 3:** frame in checker pieces, triangle bare and sweating.
- Title text comes from the text table. Leave the bar blank in the art. Leave the orange-red X button off, or use a grey disabled one.

### 6.7 Boss 2, Shadow: 1024 canvas, 3.2 u
| Layer | Shape | Fill |
|---|---|---|
| rim | `cursor.png` alpha, grown 16 px | #FFFFFF |
| body | `cursor.png` alpha at 219:412 proportion, traced as a clean vector (source is only 412 px tall) | #121110 |
| facets | the cursor's ribs, simplified to 5-6 shapes | #210014 |
| holes | 6-8 checker patches along one side, breaking the outline | #A24AF4 / #000000 |
| eyes | two white ovals on the crossguard; closed = Hansette's "u u" curves | #FFFFFF |
| edge_hot | thin strip along the blade | #E31E28 |

- **Idle:** hangs point down, eyes closed. **Copy warning 0.6 s:** turns until the *point* lies along the path, eyes open, three empty white outlines appear along the path. **Dash:** edge_hot on, `slash effect.png` behind it. **Recover 0.35 s:** edge off, point stuck in the ground.
- edge_hot is on only while touching it hurts.
- **Stage 2 / 3:** second offset rim copy, then the pommel separates and trails behind.

### 6.8 Boss 3, Wall.PNG: 1024 canvas, 3.4 x 3.1 u (points in 512 units)
| Layer | Shape | Fill |
|---|---|---|
| wall | (30,250)(482,238)(490,470)(300,474)(296,380)(216,384)(214,478)(24,474) | mortar #5E3524 |
| bricks, 4 rows | separate pieces, each a slightly different wonky block | #DD9F7D and #886149 mixed, 2-3 per row |
| hedge | spiky strip from `sv3_down_door.png`, across y 160-270 | original + ink outline |
| flames x4 | leaning teardrops, tips about (90,60)(190,20)(300,40)(420,74), each with its own pivot | #FF932B, inner #FFB524, ink |
| face | eyes 40x58 at (180,320)(330,314); the doorway is the open mouth | ink |

- **Walls:** the brick row matching the gap height slides out 60 px towards the wall's side. **Fans:** all flames lean at the player. **Mines:** mouth opens, mines roll out. **Spiral:** flames circle the top.
- **Stage 2:** a third of the bricks gone, checker behind. **Stage 3:** a paper scrap reading "Wall.PNG NOT FOUND!" (`text.png`) shows through the hole.
- Flames never use red.

### 6.9 Room objects
**Window obstacle** (9-slice, 1 u = 256 px)
- Frame: `mini frame` with 10 px ink outline. Corners fixed 64 px, edges stretch.
- Interior #FCFCFB with two pale #CDE6FA diagonal bars, tiled rather than stretched.
- Lower lip 18 px #034BE3, so it looks thick and solid.
- Separate centred layer: hourglass 0.6 u, frame #886149, sand #E4B126. Flips every 2 s, shakes when struck.

**Folder** (320x256)
- back #D6A421 with tab · 3 sheets #DFE7E9 with grey ink lines, sticking out unevenly · front #F5E5BC, bulging, one corner dog-eared.
- States: whole → burst (front half, back half, 3 loose sheets as separate layers). Current code breaks it in one cut, so no cracked state is needed.
- Drawn `Sliced`, so bulge and corner must sit inside the fixed corner zones or be separate layers.

**Hazard tile** (256x256, tiles on all sides, 2x2 cells)
- base: #A24AF4 / #121110, cell borders wobbling 3-4 px but matching at the tile edges.
- tongues: one per black cell, 3 lobes, ink line. Off = 20 px stubs, ink only. Warn = 60% height, white. On = full height, #E31E28 with #651211 [S].
- edge strip: separate ragged ink border around the patch.
- No glow, no orange haze.

### 6.10 Bullets and mine (256 canvas, small one drawn at 27 px on screen)
| Sprite | Shape | White rim | Ink | Fill |
|---|---|---|---|---|
| Small, .25 u | seed: round front, blunt tail, length 1.35 x width, tail opposite to flight | 18 | 26 | #E31E28, one white fleck |
| Big, .35 u | rounded square, 6 degrees tilt, thick X | 14 | 20 | #E31E28, X #FFFFFF |
| Friendly, .3 u | arrow pointer, stubby tail | 14 | 22 | #A8F8D8, [S] #489878 |
| Mine, .6 u | ball 60% of width, 8 uneven blunt spikes | 8 | solid | #121110, white highlight, lamp #651211 / #E31E28 |

- The seed's round front must cover the hit circle (radius .11 u, 24 px across at 108 px per unit). The tail is decoration and must trail *outside* the hit circle.
- Mine: lamp on its own layer, blinking faster over its 1.5 s life.

---
## 7. What the build needs from code
Today `Visual.Swap` changes one whole sprite. These designs need child layers with their own pivots. In order of value:
1. Gate thumb position from `_gap`, thorns from `_side`.
2. Bullet rotation to velocity.
3. Eye pupil and barrel aim, 3 lamps.
4. Lock key angle from `start`.
5. Miner's visible mine count.
6. Wing spots (a scale and swap is enough).

Cheap fallback: rest and warn as two flat sprites. This works for Spammer, Eye, Miner and Lock. **Gate loses its whole idea without the moving thumb.**

## 8. I would refuse approval if
1. Any enemy cannot be named from its black shape at 160 px beside the four heads, or the closed lock's shackle hole fills in.
2. The line has one constant width, or edges are ruler-straight.
3. It shows gradients, glow, blur, neon or colour overlays on new art, or visible pixels.
4. Faces have angry brows, fangs or glowing eyes, or an object without an attack has a face.
5. Red appears on anything harmless, including the Gate's thumb, Boss 3's flames or an X button.
6. A bullet loses its edge on any of the four backgrounds at real size (27 px), checked on actual game captures.
7. The warning cannot be read with colour removed.
8. Bin, triangle or cursor shape was redrawn when the original could be used, or outlines beside originals do not match.
9. Enemy limbs do not look like Hansette's stripes when placed next to her.
10. Plain checker is used as the danger sign.
11. Any text is baked into the art, except the artist's own `text.png`.
12. The real photo was touched or traced.

## 9. Open decisions for the user
1. Spammer as Messenger butterfly instead of a pop-up window? Recommended: yes.
2. Striped Hansette limbs across the set? Recommended: yes. Without them the enemies are separate icons with faces.
3. Limb stripes: green in L1, purple-white from L2? Recommended: yes, it follows her corruption.

**Order to draw:** small bullet and Gate first, on a real game capture beside a head. If the line and red rules hold there, continue with the rest.
