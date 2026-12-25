# Graphic direction: desktop, type, cards, icons

Skill used: grafik-tasarim. All renders are in C:/Users/vyxnyv/AppData/Local/Temp/claude/s/022962577802/scratchpad/ :
- bsg_directions.png : three directions and the pick, all at level 3
- bsg_levels.png : the pick at level 1, level 1 after a death, 2 and 4 (bsg_L1..L4.png and bsg_L1_dead.png are full size)
- bsg_cards_type.png : cards, error windows, serif voice, coin
- bsg_render.py : makes all of them from the game's own sprites

These are layout sketches. The coin, buttons and frames in them are placeholders drawn by a script, not final art. Two render rounds were done. The game-art-director and ui-ux-artist reviews were NOT run on them, so nothing here is approved for the user yet.

## What I saw
- The user's references agree on one thing: one window repeated along a path (R12, R22, R23, R25, R48, R65, R77). The repetition is the picture. R32, R36 and v4 repeat icons instead; R03 and R31 use checker as ground.
- The artist already drew the infection: noise hedge (sv2), purple/black checker (sv3), "Wall.PNG NOT FOUND!" in bold serif (sv4), a ruined wallpaper (ds_grass bg pattern) and purple/yellow/pink ds_ chrome. The desktop hardly uses any of it.
- Current RecoveryDesktop.cs: the photo window starts hidden, launcher (860x690) and shop (760x760) are nearly equal in area, and the launcher starts at x 130 and covers the second icon column.
- Conflict with a hard rule: at level 3+ Viewer() draws a Fracture on top of the photo, and at the opening a shadow sits on it. The rule says no real person's photo is altered. Move both off the print, or ask the user.

## AI cliches
In the rejected sheet:
- Angry face on everything: triangle, wall, bin and padlock all have the same two eyes and tooth row. This is the biggest tell.
- Glowing red pupils as shorthand for evil.
- Cyan/magenta split on the shadow's eye slit: the stock "glitch" sign.
- Card icons as a generic app set: shield with plus, chevrons, fork arrows, line chart, moon. None belongs to this game.
- Pixel art used as "retro". XP was not pixel art, and neither is this game.
- Everything centred, symmetrical, with equal line weight.
- The coin is a clock, which says time, not money.

In the plan:
- "Firewall" as a brick wall, "Lock" as a padlock with a face, "Eye" as an eye in a window: first ideas. Keep the object, find the twist (below).
- Floppy for Autosave and shield for Undo are first ideas too.
- Random window types in one swarm (popup, eye, gate, lock, bin mixed) reads as clip art. One trail must carry one window.
- RGB split lines (Fracture) on top of everything. Use the artist's three materials instead.
- Generic texts such as "SYSTEM ERROR", "ACCESS DENIED", "YOU ARE THE VIRUS".

Twists: the firewall is a wall of stacked error windows with one missing, so the gap is a closed window. The lock is a padlock whose shackle is the artist's anchor from Hansette's back. The Eye is a photo viewer window whose picture follows you.

## Three directions
| | Idea | Good | Bad |
|---|---|---|---|
| A Solitaire trails | One error window bounces on the taskbar and leaves its copies, like a won game of solitaire | Moves, closest to the references, few assets, trail length = infection | Two big UI windows hide much of the arc; alone it looks the same at every level apart from amount |
| B Garden grows over the desktop | The arena hedge grows up from the taskbar in that level's material | Only this game can do it; joins desktop and arena; art exists | Static, and reads as decoration without windows |
| C Icon plague | Files copy and rename themselves until the desktop is full | Funny, cheap | Fake icons compete with the real ones, tiny labels, looks like a grid; weakest render |

**Pick: A, with B's hedge behind it.** The trail is the virus acting, the hedge is what it leaves. C is dropped, except one joke: at level 3 Tutorial.txt becomes "Tutorial (2).txt".

The one rule: **the window frame stays the same; its face takes the material of the level.** Clean paper, noise, checker, then black serif text.

## Spec (1920x1080, origin top left, px)

### Fixed layout
| Item | x, y, w, h | Note |
|---|---|---|
| Icon columns | centres x 86 and 232, first icon y 52, step 186 | keep-out 0,0,306,500: no trail or hedge here |
| Launcher "İmlecin Laneti.exe" | 316, 76, 860, 612 | front, biggest |
| Photo print, inside launcher | paper 348,168,314,314; photo 290x290 | uncropped (source is 700x700), untouched; lock sits on the paper corner, never on the photo |
| Demo, inside launcher | 686,168,458,314 | black 3 px rim |
| Premise | 348, 522 | 34 px, two lines, left aligned |
| Play | 824, 550, 320, 110 | 40 px bold, the only button this size |
| Shop "Upgrade.exe" | 1210, 122, 680, 640 | 46 px lower than the launcher so they do not look like twin panels |
| Shop rows | six, 75 high, step 81, starting 146 below the top | name 28 bold, effect 24, price 154x58 |
| Purse | coin 52, number 44 bold | last run at the right, 27 |
| Hansette | 1290, 878, 600, 132 | purple ds_mini frame, artist's Hansette, not the polygon head |
| Taskbar | 0, 1028, 1920, 52 | |

The photo goes into the launcher because it is the prize: prize at left, rule at right, button below. After level 1 is won it may also open in its own window from the taskbar.

### Infestation
Trail window 340x176, title bar 40. A new copy every 60 ms, gravity 8 px per step, step 46 to 58 px, bounce 0.86, floor at y 1028.
| Level | Trails and copies | Window face | Hedge | Wallpaper, taskbar |
|---|---|---|---|---|
| 1 | 1 trail, 10 | paper #F2F2E6, blue frame | none | clean |
| 2 | 2 trails, 22 + 30 | sv2 noise, blue frame | sv2, bottom left, about 330 high | clean |
| 3 | 3 trails, 24 + 30 + 14 | sv3 checker, purple frame | sv3 along the whole bottom | clean |
| 4 | 4 trails, 24 + 30 + 14 + 40 | white #F8F8F8, serif text, purple frame | sv4 bottom and top right | ds_ wallpaper, yellow taskbar, pink clock |

Free wallpaper covered in my sketches: 12, 60 and 74 % for levels 1 to 3. At level 4 the whole wallpaper is swapped. Level 1 after a death: 35 %.

**After a death:** the head that killed you bounces across the bottom in 19 copies, 170 px wide, step 46. It is the strongest image in the set, and the artist drew it. Each death at the same level adds one head trail, up to 3; winning a level clears them. The game must remember the killer; I did not find that value in the desktop code. If it is missing, use the most common enemy of that level.

Behaviour: only the front window of a trail trembles, 3 px, 10 times a second. Old copies stand still, so the eye finds the live one. Trails pass behind launcher, shop and Hansette, never in front. With screen shake off, draw the finished trails with no motion. Up to 108 images overlap at level 4; bake old copies into one texture for the web build and measure it.

### Type
| Voice | Face | Use |
|---|---|---|
| Windows, and Hansette when she talks | DejaVu Sans Condensed, already in the game, has Turkish letters | title bold; 40 / 34 / 28 / 24. Nothing under 24 except trail buttons and icon labels (21) |
| Broken file | bold Times-style serif, as in the artist's text.png | only for a missing thing |

- For new serif text use Tinos Bold or Liberation Serif Bold: open licence, same widths as Times New Roman, Turkish letters. Do not ship times.ttf. My sketches use the Windows Times as a stand-in.
- Serif rule: black #000000 on #F8F8F8, two lines, "Name.PNG" then "BULUNAMADI!", line step about 0.9 of the size, cut by the edge of the shape. No outline, slant, colour split or shake.
- BULUNAMADI! is wider than NOT FOUND!. Size it to the longest line (76 beside 92 in my sketch).
- The serif never carries a joke or an instruction. It only names what is gone, and it always names a real part: Pencere.PNG, Tamam.PNG, Duvar.PNG.
- No pixel font, no terminal font.

### Error texts
Titles are the graphic, because a trail shows only titles. One short word, up to 10 letters. Body up to two lines of 18 letters. All from the text table.
| Level | Title | Body | Button |
|---|---|---|---|
| 1 | Hata | Bu hata bulunamadı. | Tamam |
| 1 | Yardım | Yardım da bende. | Tamam |
| 2 | Kopya (7) | Yedi tane yaptım. Biri senin. | Tamam |
| 2 | Sıraç_22 | Sıraç yazıyor. Yani ben. | Tamam |
| 3 | Hayır | Bunu kapatayım mı? | Hayır |
| 3 | Duvar | Duvarı ben ördüm. | Hayır |
| 4 | Pencere | Pencere.PNG BULUNAMADI! | Tamam.PNG |
| 4 | Tamam | Tamam.PNG BULUNAMADI! | Tamam.PNG |

These lines are new proposals and need the user's yes. Trail windows are not clickable; the real Play and Buy buttons never get broken text.

### Cards
A card is two windows, because the deal has two sides.
- Yours: 380x440, blue frame, white face, title 31 bold, picture area 300x220, effect 28.
- Hers: 360x176, purple ds_ frame, title "Hansette alır", cost 28, shifted 34 right, overlapping the bottom 28 px. It sits in front: the price is never hidden.
- Three cards with step 410. Four cards (Yönetici upgrade): step 410 still fits 1920 (1624 wide).
- No X on a card; it looks like a close button. Hover: her window slides down 12 px, yours lifts 8 px.

### Icons (11)
512 px canvas, shown at about 200 on cards. Outline 12 to 16 px at 512, uneven, #121110: the artist's heads measure 2 to 3 % of their width on two of three heads. One flat fill, one shade, no faces.
| Card | Picture | Source |
|---|---|---|
| Copy | two notepads | notepad icon |
| Quarantine | warning triangle under a turned glass | uyari icon + draw glass |
| Undo | heart with a bent arrow going back around it | kalp + draw arrow |
| Fork | sword cursor with two blades | cursor, redraw blade |
| Drag | slash with the sword at its end | slash effect + cursor |
| Clipboard | clipboard holding a caught bullet in the friendly colour | draw |
| Defrag | sword with two blocks circling | cursor + draw blocks |
| Autosave | notepad with a big green tick | blue notepad + checkbox check |
| Track changes | sword dragging a thick ink line | cursor + draw line |
| Recycle | bin | recycle bin |
| Zip | folder with an open zip, stuffed too full | draw |

The desktop icons are soft and shaded, the arena art is hard outlined. Shaded icons are fine on cards and desktop because those are windows. Anything lying in the grass needs the black outline.

**Coin:** gold disc #FFC61A, uneven outline #121110, one cut-out mouse arrow in #121110 (12:1). Readable at 32 px in the sketch. I first tried Hansette's melon stripes; at small size they read as heat, so I dropped them. Final coin must be hand-shaped, the sketch is a perfect circle. **Recycle token:** white crumpled paper ball, black outline, the green arrows #019A02 on it. Plain green would vanish on grass.

### Colour
| Use | Hex |
|---|---|
| Text | #13264E |
| Paper / white / field line | #F2F2E6 / #FFFFFF / #7F9DB9 |
| Blue frame | #034AE2, light band #1978FB |
| Purple frame | #640063, light band #6A0376 |
| Checker | #A24AF4 / #000000 |
| Outline | #121110 |
| Coin | #FFC61A |

Red only for damage. The existing orange X (#DF4A15), the melon arrow and the red notebook are the artist's and stay on the desktop.

### Contrast, measured on the sketches (limit 4.5:1)
Pass: launcher title 4.8, premise 13.2, Play 13.8, shop effect text 14.8, price you cannot afford 5.9, purple title 11.2, Hansette 13.2.
Fail:
- White clock on the blue bar 3.5, on the pink bar 3.9. Darken the bar behind the digits, or use dark digits, then measure again.
- White icon label on sky 2.1 by fill colour. It depends fully on its dark 2 px outline (#20304F); keep that.
- White on checker purple is 4.35: never put text straight on checker, always on a paper strip.

## I would refuse approval if
1. Any new enemy, wall or icon has eyes and a tooth row it does not need.
2. Pixel edges, glow, colour split or a tint over the screen appear anywhere.
3. The photo is covered, cropped, tinted or cracked.
4. A trail or hedge touches launcher, shop, icon labels or Hansette's text.
5. The Play button is not the first thing found within 3 seconds at level 4.
6. One trail mixes different windows, or all levels differ only in amount.
7. Serif is used for jokes, or sans for a missing file.
8. Outlines are even and mechanical when put beside the four heads at the same size.
9. Coin or bullets are not readable at real size on grass, purple noise and white wall. I have not tested bullets.
10. Any text under 4.5:1 or under 21 px, or a Turkish letter missing.
11. It is shown to the user without real renders side by side and without the two reviews.

## Open questions for the user
- Does the opening shadow on the photo count as altering it? Suggest: move it beside the print.
- Wall art says "Wall.PNG NOT FOUND!" in English inside the image. Suggest: keep the artist's walls, use Turkish only for new text.
- Are the new error lines in the right voice?
