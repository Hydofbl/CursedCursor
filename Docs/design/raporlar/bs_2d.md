# 2D art: the hand, the recipe, the contrast plan
Mode: GUIDE · 2D cartoon roguelite · sprite art · style exploration (before final assets)

Evidence, all in `C:/Users/vyxnyv/AppData/Local/Temp/claude/s/022962577802/scratchpad/bs2d/`
- `board.png`: options at game size (108 px = 1 u) on grass, sv2, sv3, sv4, white wall, beside two original heads
- `zoomb.png`: the same options at 3x beside an original head
- `zoom.png`: close crops of the artist's line
- `ink.py`: SVG drawing kit that implements section 2. `test.py`, `meas.py`: board and measurements

These are recipe tests, not final sprites.

## 1. What the artist does (measured)
**There are two hands in the project.**
- INK hand: heads, slash. Black line, flat fill, hard edges. The arena uses this one.
- AIRBRUSH hand: recycle bin, warning triangle, notepad, msn. No outline, soft gradient, hard offset shadow to the lower right (black on the bin, navy #001172-ish on the triangle). The desktop uses this one.
- The cursor sits between them: flat red bands, some soft shading, a white keyline round the silhouette.
- Pasting the bin or triangle into the arena unchanged will look like another game. Redraw it in ink, or keep it inside an XP window.

**Outline** (width as % of mean bbox size, normals cast inward along the outer contour)

| Sprite | p5 | median | p95 | CV | colour |
|---|---|---|---|---|---|
| batuhan | 1.25 | 2.42 | 2.51 | .27 | #000000 |
| dora | 0.71 | 1.57 | 2.28 | .34 | #000000 |
| tunca | 1.01 | 2.02 | 3.03 | .32 | #000000 |
| ataberk (only 32% measurable: hair is line-coloured) | 0.77 | 1.89 | (5.84, polluted) | (.65) | #121110 |
| slash | 1.05 | 1.93 | 4.49 | .53 | #000000 |
| iron heart (dense icon) | 0.32 | 1.03 | 1.55 | .43 | #000000 |

- Working median is 2.0%. On a 140-155 px head that is about 3 px.
- Thin places drop to 0.5x the median, thick ones reach 1.5x (slash 2.3x, where strokes merge in the notches).
- Width changes slowly, about 2-3 swells per outline. It is pen pressure, not jitter.
- Bottom is not reliably heavier: tunca bottom 2.25 vs top 1.44, but dora top 1.99 vs bottom 1.49. Use only a slight bottom bias.
- Interior lines (ear, glasses, mouth): 1.3-2.4% at their widest; they start as a hair and end in a round blob.

**Contour wobble:** deviation from a smoothed contour is 0.06-0.12% of size at small scale (p90 up to 0.35%) and 0.35-0.65% at larger scale. The edge itself is confident and clean. The unevenness is in line WIDTH and in lopsided shapes, not in a shaky edge.

**Corners:** round, swollen outer curves; sharp V where two forms meet; strokes overshoot or step slightly where the pen was lifted (batuhan's jaw, ataberk's glasses). Slash tips are long sharp points with small round pen ends.

**Shade: correction to the brief.** The heads have ZERO shade steps. Each area is one flat colour. Shade appears only on objects:
- slash: #E0E0E0 -> #969696, value x0.67, hue shift 0, straight-edged facet, about 19% of the fill; white edge light about 4%
- kalp: body #651211, light #EE222B, line #C3091F; hue shift only 3-4 degrees

So: one step, same hue, value about x0.65-0.8, hard edge.

**Highlight:** one closed flat shape, upper left (kalp leaf, slash white edge). Never blurred in the ink hand. Eyes are plain black blobs with no catchlight.

**Texture:** none on clean ink sprites. sv2/sv3 add fine RGB noise and hard purple/black checker patches (#A349F5 / #000) with straight cuts. Corruption is applied over a clean drawing.

**White keyline is the artist's own habit:** cursor, recycle arrows and the sv4 heads all have it.

## 2. Recipe for SVG
Draw at on-screen size units, export at 512-1024 px, let the engine downscale.

1. Place 6-12 points by hand, lopsided by 3-5%. Curves through them; mark hard corners explicitly. No mirror symmetry, no `<circle>`, `<rect>` or `rx` as a visible silhouette.
2. Line = a filled ring between an outer and an inner contour. Never SVG `stroke` for the ink.
3. Width = median x clamp(1 + 0.52·slow noise (1-3 cycles) + 0.16·down-facing, 0.48, 1.60), plus one pen lift: about 6% of the outline at x0.6. My first version (0.24 noise) gave CV .16, too even. This one gives CV .30, p5-p95 0.51-1.54, inside the artist's range.
4. Contour wobble 0.4% of size, up to 7 cycles. More looks nervous.
5. Median line on a 1080p screen:

| Object | Line |
|---|---|
| bullet, small pickup (up to .4 u) | 2.6 px |
| big bullet, mine, coin, enemies (~1.5 u) | 3.0-3.3 px |
| bosses (3.2 u) | 4.5-5 px outside, 2.5-3 px inside |
| card icon | 2% of icon size, never under 2 px as displayed |

6. Fills flat. Characters 0 shade steps. Objects at most 1, hard edge, lower right, 15-25% of the fill. Objects under 28 px: no shade, only the white cut.
7. Highlight: one white leaf or wedge, upper left, 3-5% of the area.
8. Inner lines: tapered, one round end, at most 5 per small enemy.
9. Enemy faces use the head vocabulary: black blob eyes, one short mouth stroke. No pixel teeth, no glowing eyes.
10. Rim = white keyline 1.3 px (bullets, coins) or 1.6 px (mine, enemies) outside the black.

| Colour | Base | Shade |
|---|---|---|
| ink | #000000 | - |
| danger red | #EE222B | #C3091F |
| dark red | #651211 | #000000 |
| player / friendly | #8FE8C4 (eyeballed from the cursor) | #4FB894 |
| warning yellow | #FFD700 | #C79A00 |
| flame | #F5822A | #FFD700 core |
| steel | #DFDFDF | #959595 |
| paper | #F4E9D8 | #B9AA8C |
| XP blue | #2E6BF0 | #1D49B0 |
| dark object | #2A2A30 | #141418 |
| corruption | #A349F5 | #000000 |

**Never:** even-width stroke; geometric circle or rounded rect; gradient, blur, glow, soft shadow; grey-black tinted outline; two or more shade steps; rough or sketchy double lines; coloured outline on arena objects; noise on clean-stage sprites; pixel steps; mirrored halves; text baked into a sprite; a photo inside an ink outline.

## 3. Value and colour plan
WCAG contrast against each floor's 5th percentile / median / 95th percentile pixel:

| | grass | sv2 | sv3 | sv4 | white wall (median) |
|---|---|---|---|---|---|
| black | 6.7/10.7/14.1 | 1.9/3.4/5.8 | 1.6/3.3/9.3 | 1.8/3.1/6.3 | 19.6 |
| white | 3.1/2.0/1.5 | 10.8/6.1/3.6 | 13.5/6.4/2.3 | 11.7/6.7/3.3 | 1.1 |
| red EE232B | 1.4/2.2/2.9 | 2.5/1.4/1.2 | 3.2/1.5/1.9 | 2.7/1.6/1.3 | 4.0 |
| yellow FFD800 | 2.3/1.4/1.1 | 7.7/4.4/2.6 | 9.7/4.6/1.6 | 8.4/4.8/2.4 | 1.3 |
| friendly 8FE8C4 | 2.2/1.4/1.0 | 7.4/4.2/2.5 | 9.4/4.4/1.6 | 8.1/4.6/2.3 | 1.4 |
| purple A349F5 | 1.4/2.2/2.9 | 2.5/1.4/1.2 | 3.1/1.5/1.9 | 2.7/1.5/1.3 | 4.1 |

**Red never reads by itself.** It is 1.4-1.6 on purple. The edge has to carry it.

Share of floor pixels where the edge reaches 4.5:1:

| Floor | black line only | black line + white rim |
|---|---|---|
| grass | 100% | 100% |
| sv2 | 24% | 100% (min 4.58) |
| sv3 | 31% | 100% (min 4.58) |
| sv4 | 22% | 100% (min 4.58) |
| white wall with text | 85% | 100% (min 4.69) |

Every colour is at least 4.58:1 from either black or white, so the pair is safe on any future floor.

Rules:
- Every bullet, mine, coin and pickup: black line + white rim, in all stages.
- Enemies: white rim from sv2 on. On `board.png` dora's dark hair sinks into sv3 while the skin stays clear. Clean grass needs no rim. The rim is an outer layer; the head drawings are not altered.
- Bright red fill belongs to bullets, armed mines and hit telegraphs. The XP close button on windows is the one inherited exception; keep it small.
- New enemies: large light or yellow fill (steel, paper, yellow). Avoid purple as the main fill in stages 2-4 (1.4-1.5) and green in stage 1.
- Friend and foe differ in SHAPE as well as colour: round = hurts, pointed = yours.
- Ground hazards stay dark so that bullets remain the brightest red on screen.

## 4. Options and picks
See `board.png` and `zoomb.png`, left to right.

**Bullets**
- A. Red ink blob with one white cut; friendly = pale green shard. **Pick.** Largest red area at 27 px, honest round hitbox, reads on all five floors. Shard repeats the slash splinters.
- B. Red shards for enemies too. Good direction cue, but less red area and enemy and friendly become the same shape. Keep for one special aimed attack at most.
- C. XP close-button squares. Funny and on theme, but the X is mush at 27 px and it suggests "click me". Use only as the big bullet of the error-window boss.

**Mine**
- A. Minesweeper mine: near-black when dropped, fully red when armed. **Pick.** From the XP world, unique spiky silhouette, state change visible in silhouette colour.
- B. Warning triangle redrawn in ink, yellow -> red. Clearest meaning. Hold it for the L1 error boss and popups, otherwise it loses value there.
- C. CD. Weak: reads as a pickup or a ring.

**Hazard tile**
- A. Red/black checker: rejected. Red bullets disappear into it.
- B. Scorched dark tile with red flames: works, but red flames compete with bullets.
- C. Red hatch: rejected. Same camouflage, looks like a UI placeholder.
- D. Dark red/black missing-texture checker with a few orange and yellow ink flames. **Pick.** Ties to the artist's sv3 checker, bullets stay the only bright red. Needs: warning state (outline only, about 0.6 s is a playtest value), 2-3 flame frames, ragged ink edge + white rim round the whole patch, flames not repeated on every tile.

**Coin**
- A. Gold coin with a cursor-arrow cut. **Pick.** Only yellow pickup, reads at 40 px everywhere.
- B. Paper file. Fits "files" as currency, but pale on the white wall and confusable with cards.
- C. Floppy. Good drawing; reserve it for the Autosave card.

## 5. What makes me refuse approval
1. Line CV under .25, or any plain SVG stroke or perfect circle as a silhouette.
2. Any bullet, mine or pickup without the black + white pair, or an edge under 4.5:1 on any of the five floors.
3. Gradient, glow, blur, colour overlay, or more than one shade step in the arena.
4. Bright red on something harmless.
5. Friendly and enemy bullets that differ only by colour.
6. An airbrushed desktop icon placed raw in the arena.
7. Next to an original head at game size, the new sprite's line is visibly thinner, thicker or cleaner.
8. Small bullet not identified at 27 px on sv3 in motion. I tested stills only; needs a play-mode capture.
9. Hazard tile where a red bullet on top is not found at once, or an obvious repeating grid over 3x3 tiles.
10. Pixel edges, or the rejected pixel sprites traced into vectors.
11. Original heads, Hansette or the photo altered.

Approval procedure: two render-and-fix rounds, each on all five floors beside batuhan and dora at game size.

## Limits
- Head size on screen (140-155 px for batuhan) comes from the brief's 1.3 u; confirm in Unity.
- Floors were tested as stills, without the arena's tints, post effects or motion.
- Current final checks on enemies, bosses, cards and UI are not done; only bullets, mine, tile and coin were drawn.
- Test-kit flaws not to copy: the C friendly bullet has stray white dots; option B tile cuts flames at the tile border.
