# Style vote: concept-artist
**The artist is right.** I approved my five enemies last round, and that was wrong. I checked line width, contrast and silhouette. I did not check *what the artist would choose to draw*. Matching the pen is not matching the hand.

Seen: cmp_chars, cmp_boss, cmp_ui, props and icons sheets, originals. Score is for "same hand" only. 4 or more = keep.

## The artist's design language
| | Artist (arena) | My enemies |
|---|---|---|
| Subject | Specific people. The joke is *who it is* | Generic objects with a face stuck on |
| Body | Head only. Floats | Arms, legs, boots: mascot / cereal-box language |
| View | 3/4 turn, ear on the near side, face pushed right | Front view, tilted a few degrees |
| Silhouette | One big hair mass plus one odd accent (ponytail, hoop, glasses) | Symmetric toy shape |
| Detail | Large empty areas, tiny features | Spots, stripes, thorns, arrows everywhere |
| Shade | None on heads | Shade band on nearly everything |
| Colour | Skin and hair browns, 2-3 large colours | Candy blue, yellow, lime |
| Humour | Deadpan. Nobody performs | Posing: waving, hugging, sleeping |

Measured share of strongly saturated pixels (saturation > .6, near-black left out): **heads 0 / 0 / 0 / 21%** (Batuhan's browns are the 21). **Butterfly 58-81%, lock 64-73%, gate 45-48%.** Bin and webcam are low (2-5%), so colour is not their problem; the character design is.

The artist does use strong colour, but on the desktop icons, the heart and the garden. In the arena, *characters* are muted.

## Scores
| Sprite | Score | Strongest reason | Redesign instruction |
|---|---|---|---|
| enemy_popup / _warn | 1 | Candy-coloured mascot, front view, no person in it | Drop the creature. Wings become something a head wears; flat, max 2 muted colours |
| enemy_eye / _warn | 2 | Muted, but a one-eyed monster on legs in boots | Remove legs, boots, face role. Keep only the webcam as a prop on a head |
| enemy_gate / _warn / thumb | 1 | A UI widget with feet; the face is a sticker | Keep the scroll bar as a plain object, drop feet and arms, put a real head where the thumb is |
| enemy_bin (3 states) | 2 | Closest to an original icon, then given a mascot face and legs | Retire as an enemy. The bin already has its desktop meaning |
| enemy_lock / _open / key | 1 | Stock "cute padlock", hugging arms, saturated gold | Remove face and arms. Padlock becomes a dull steel prop on a head |
| boss_error (3 stages) | 2 | Gnome-hat triangle with cartoon sweat drops; smooth, posed, glossy | Straight triangle as in `uyari icon`, no curl, sweat, highlight or second shade. Best: one of the heads stuck in the frozen window trail, triangle as the sign |
| boss_shadow / _hot | 3 | Right idea and the artist's shape, but thick, rounded and given a mask face | Trace the real cursor with its thin points and sharp ribs. Remove the face mask |
| boss_firewall / _2 | 2 | Storybook oven-house: rounded, evenly shaded stones | Use the artist's hedge as the body, flat. Few flat bricks, no arch. Head or empty doorway instead of brick eyes |
| bullet, bullet_big | 4 | Tiny flat blob, same two reds as the heart | Keep. Drop the shade on the big one |
| bullet_friend, shard | 4 | Repeats the slash splinters | Keep |
| mine / mine_hot | 3 | Clean clip-art gloss, evenly spaced spikes | Uneven spikes, flat fill, remove the gloss |
| coin_kb | 3 | Generic game coin with shine arc | Flat disc, no arc, rougher arrow cut |
| token | 4 | Borrows the bin's own arrows | Keep |
| flames (3) | 2 | Emoji fire with inner flame | One flat orange, long sharp slash-like tongues |
| block_folder, sheet | 3 | Believable object, but shaded like stock art | Remove bottom shade, crooked tab, fewer paper lines |
| block_frame | 4 | Neutral, close to the XP frame | Keep; drop the diagonal shine |
| hourglass | 3 | Neat and symmetric | Lean it, flatten it, sand as one shape |
| hazard_tile / _warn | 4 | Comes from the artist's checker | Keep |
| card and shop icons (new ones) | 4 | Same soft bevel, tilt and navy offset as `uyari icon` and `notepad` | Keep. Drag's glove hand (3) is a mascot hand: use the arrow pointer. Quarantine's ladybug (3): simpler, darker bug |
| Icons made from originals (recycle, damage, health) | 5 | They are the artist's drawings | Keep |

Desktop trail art was not in this comparison, so I give no score.

## Vote for the five enemies
| Direction | Same hand | Attack readable | Verdict |
|---|---|---|---|
| Objects with faces and limbs | 1 | yes | **Reject.** This is the mismatch the artist saw |
| Limbless objects | 2-3 | yes | Fallback only. Fits better, but loses the game's joke |
| **The artist's heads wearing the Windows thing** | 4-5 (expected, not tested) | yes | **My vote** |
| New heads drawn by us | 2 | yes | Reject. We would be imitating portraits of people we do not know |

**Why:** the game's joke is that your friends are inside your computer. The prop shows the attack, the head carries the style. The heads also already exist in the artist's own sv2, sv3 and sv4 versions, so corruption comes free.

**The five** (prop at least as wide as the head, or it will be mistaken for the ordinary heads)
1. **Spammer = Dora with butterfly wings** spread behind the hair like a huge bow. 12 pale wing spots; wings snap open and the spots turn red = ring of 12.
2. **Eye = Tunca with a webcam clipped on top**, cable hanging down. The camera turns to aim. Three red lights come on across the black lenses = three fans.
3. **Gate = a head as the thumb of a tall scroll bar.** It slides to the height of the gap and waits, unimpressed. Thorns grow on the dangerous side. Any of the four heads can sit there; the bar is the silhouette.
4. **Miner = Ataberk with three grey Minesweeper tiles clipped down the ponytail.** Tiles flip to show mines, then drop off; the ponytail is empty until they return.
5. **Lock = Batuhan with a big steel padlock hanging from the hoop earring**, covering the lower face. Closed: eyes just above it, cuts bounce. Open: shackle swings, padlock drops aside, whole face free = hit now. The key turns in the lock, showing the two-arm spiral.

## Rules for the next round
1. Use the artist's head pixels untouched. Work on copies. Only add layers behind and in front. No repainted eyes, mouths or skin; expressions come from tilt, squash and the prop.
2. Props: flat, no shade, max 2 muted colours plus ink. Red only for the warning. Target: less than 20% strongly saturated pixels outside warnings.
3. No limbs, no faces on objects, no sweat drops, gloss or sparkles.
4. Turn props to the same 3/4 view, and let them overlap the hair so they look worn, not pasted.
5. Props get the head's line width measured on that head at final size.

**Kindness:** these are real friends. Props are accessories, never insults: nobody goes in a bin, no gore, no mocking of faces, bodies or hair. When beaten they are *freed*: the prop breaks and the head pops away.

## Must be settled before drawing
- **Consent:** ask the artist and the four friends if the heads may carry props. They are already enemies in the game, but this is a new use.
- **Confusion with ordinary heads:** Hunter and Thrower use the same faces. Test black silhouettes at 160 px: prop heads against plain heads must differ clearly.
- **Repetition:** four faces do more work. If it tires, ask the artist for one new head; that beats any object we can draw.

**Next step:** build ONE, Tunca with the webcam (smallest addition), and show it to the artist beside the original before making the other four. My own approval should not count alone this time.
