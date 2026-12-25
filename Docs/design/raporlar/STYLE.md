# Cursed Cursor: agreed style and production contract
Merged from bs_concept, bs_2d, bs_ad, bs_ui, bs_graphic. Where they disagreed, the decision here wins. HARD USER RULE: the game is NOT pixel art. Nothing counts as done until all five art skills approve it.

## One rule
If it can hit you, block you or be cut, it wears the black ink line. If it is Windows (desktop, cards, icons), it does not. The virus never draws; it only damages finished art.

## Decisions
- Line, fill, rim: bs_2d.md section 2. Use `ink.py` (copy in art/). Flat fills, black uneven ring line, at most one hard shade. No gradient, blur, glow, pixel steps, plain SVG stroke, perfect circle or mirrored halves.
- Every arena sprite is exported twice: `name.png` (no rim) and `name_r.png` (with the thin white rim; used from level 2 on). Bullets, mines, coin and token always have the rim, so export them once.
- Enemies: concept-artist's set. popup = messenger-style butterfly (own drawing, no logo copy, no red-orange wing), eye = webcam, gate = scroll bar, bin = the artist's recycle bin REDRAWN IN INK with three mines inside, lock = padlock. Hansette's striped limbs tie them together: green stripes (one version; no level variants).
- Faces: two solid black ovals, small deadpan mouth. No angry brows, teeth, red pupils. No faces on objects, bullets, coins, cards.
- Red only for things that hurt now, or the warning just before. Bullets #EE222B.
- Enemy bullet = round blob with one white cut. Big bullet = larger blob, one shade. Friendly = pale green shard, pointing right (+x); code rotates it.
- Mine = Minesweeper mine, near-black; `mine_hot` = red.
- Hazard = dark maroon/black checker with orange-yellow ink flames; warning state = outline only.
- Bosses: error = window cascade with the ink triangle bursting out; shadow = the player's sword cursor inverted with white rim; firewall = "Wall.PNG" brick + hedge + flames + doorway mouth. Hansette is not touched.
- Card icons: ui-ux-artist's 11 metaphors and "soft hand" (no black outline, like the artist's bin/warning/notepad icons).
- Desktop: graphic-design pick A (solitaire trails) with B's hedge behind. Trail window = one window repeated; its face takes the level's material.
- Coin = gold disc, uneven, cursor-arrow cut. Token = white crumpled paper with green arrows.
- Never touch: the photo IMG_0022, any original file. Work on copies. No baked text except the artist's own art.

## Technical contract
- Transparent PNG, sRGB, straight alpha. 256 px per world unit for arena sprites unless noted. Sprite centre = body centre = pivot (centre of the canvas). All layers of one enemy use the same canvas and pivot. Keep at least 6 px empty margin.
- Tall enemies ~1.5 u; bosses ~3.2 u; the artist's heads are about 1.3 u tall.
- Icons 512x512.
- Python with PIL, numpy, scipy, cv2 is available; Chrome/Edge headless renders SVG to PNG. Put scripts beside the output so everything can be regenerated.
- Write only inside your own art/<folder>. Do not write to the game folder. Do not touch Unity.
