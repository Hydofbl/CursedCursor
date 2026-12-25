# Cursed Cursor: UI/UX audit of the real screens

Coordinates are x, y, w, h from the top-left of the 1920x1080 canvas unless marked "local" (centre-anchored, y up, as in UiKit). Paths are under `Assets/Scripts/`.
"Measured" means read from the captures. "Code" means I read it but never saw it on screen.
All captures are English. Turkish was checked by measuring text widths only.

## Verdict per screen, as it is now

| Screen | Verdict | Why |
|---|---|---|
| Card window | APPROVE, with fix 6 | Power and price are clearly split, focus is visible, every text fits |
| Boss bar | APPROVE | Text 5.81 / 6.59 / 11.89:1 at levels 1 / 2 / 3; the goal is written next to the name |
| Arena HUD and guidance | REFUSE | Names no local goal, never shows the key, counts the wrong enemies |
| Minimap | REFUSE | A small camera picture with no visited, current, key or boss mark |
| Hazard floor | REFUSE | Danger and decoration use the same checker |
| Result | REFUSE | Small window, no total, no next step |
| Game over | REFUSE (code) | Two buttons do the same thing; the loss of cards and level is not stated |
| Pause and settings | REFUSE (code) | No card list, volume or language |
| Launcher | CONDITIONAL | My captures predate the art import; needs one fresh capture |
| Shop | REFUSE | Icons unused, coin too small, last row touches the frame |
| Desktop | APPROVE, with fix 13 | Icon labels measure 2.1:1 |

Mocks: `ui_mocks/ui_hud.png`, `ui_result.png`, `ui_gameover.png`, `ui_pause.png`.
They use the captures, the artist's frames and the icons already in the game. Numbers in them are examples.

## P0: the player cannot tell what to do, or is told something wrong

**1. Objective strip says the goal and the next step.** `UI/PermissionPanel.cs`, `Update`
- Window 570, 6, 780, 96, in the frame of the current level. Title row: run goal, 26 px, left; room count, 26 px, right. Paper row #F2F1E4: next step, 30 px, #13264E (13.06:1).
- Title: TR "Hedef: Sarı anahtarı bul" / EN "Goal: find the yellow key". With the key: TR "Hedef: Bekçiyi yen" / EN "Goal: beat the guardian". Right: TR "Oda 4 / 11" / EN "Room 4 / 11".
- Next step, first match wins:

| State | TR | EN |
|---|---|---|
| Start room | Üstünden geç. Kırmızıdan kaç. Kalan düşman: 1 | Swipe through. Dodge the red. Enemies left: 1 |
| Key room, fighting | Anahtar burada. Kalan düşman: 3 | The key is here. Enemies left: 3 |
| Risk room, fighting | Riskli oda: 3 kat coin, 1 kart. Kalan düşman: 3 | Risky room: 3x coins, 1 card. Enemies left: 3 |
| File room, fighting | Dosya burada. Kalan düşman: 3 | The file is here. Enemies left: 3 |
| Any other fight | Kapılar kilitli. Kalan düşman: 3 | Doors locked. Enemies left: 3 |
| Room cleared, no key | Oda temiz. Bir kapı seç. | Room clear. Pick a door. |
| Room cleared, key held | Kilitli kapı açıldı. Bekçiye git. | The locked door is open. Go to the guardian. |

- The count is `Room.SpawnedEnemyCount`. In rooms with waves it covers the current wave only, so add waves still to come or the number will jump up.
- Hide the strip in the boss room, where the boss bar takes the same place.
- Why: inside the key room it still says "Find the yellow key", and in a fight it never says the doors open when the room is clear.

**2. Show the key.** `Virus/RunHud.cs`, `Build` and `Update`; `Map Generation/DungeonController.cs`, where `HasKey = true`
- Status slot 466, 1028, 46, 46: `shop_admin` icon, grey at 45% on #0A0014 before, full colour on #ECE9D8 after. That icon also stands for the Admin upgrade, so a separate key drawing would be better.
- Shield state goes in the slot before it, 414, 1028, 46, 46. Remove the "Shield / " text prefix and leave the Shield card out of the card row.
- On pickup the key flies from the last enemy to the slot, then `Notify`: TR "Anahtar sende. Bekçinin kapısı açıldı." / EN "You have the key. The guardian's door is open."
- Why: the most important item of a level is won with no picture and no HUD change.

**3. Replace the camera minimap with a drawn room map.** New `Virus/RoomMap.cs`, built from `RunHud.Build`; data from `DungeonController.LoadedRooms`, `CurrentRoom`, `HasKey`; hide the minimap image in `Canvas.prefab`
- Window 1640, 6, 274, 214, paper #0F1436. Room cell 46x34, step 54x42, corner 5, rim 3 px. Links 5 px, #8A97C9. Fit the grid to the window (level 4 may need smaller cells).
- Current: white fill, #F0A028 rim, cursor icon. Cleared: #5F7FB8 fill, #ACDBFF rim. Known, not entered: dark fill, #8A97C9 rim (6.26:1).
- Icon and rim: key #FFDD40, file #4DFFD4, card #C48CFF, risk #FFAA3C, guardian #FF877A with a lock until the key is held.
- Draw only rooms already entered and their neighbours.
- Why: at levels 2 to 4 the player cannot see where they have been. Dropping the second camera may also save render time (not measured).

**4. Danger must not look like decoration.** `Virus/RoomLayout.cs`, `Update` (hazard sprites); `Virus/RoomDecay.cs`; `RunPowers.cs`, `_zone`
- Measured: hazard against the level 3 floor 1.57:1; harmless purple checker against the same floor 1.48:1. Both miss 3:1, and both are checkers.
- Every active hazard gets a 5 px #EE222B edge with a 3 px white line outside it (white on that floor 10.1:1), like the bullets, plus moving flames. No active hazard without flames.
- Warning state: yellow #FFE600 edge, no flames. This matches the colour rule in the new `VirusDirector.cs` (yellow is coming, red hurts).
- Harmless rot inside the walkable floor stops using a checker: use noise or torn patches. Keep the checker for walls.
- Why: "Everything red hurts" is the only rule the player gets, and dark red on purple does not read as red.

**5. Game over tells the truth and gives two real choices.** `Canvas.prefab` GameOver; `Upgrades/RunProgress.cs`, `Lose`; `Managers/SceneManager.cs`, `ReloadScene`. Mock: `ui_gameover.png`
- Now: `Lose` resets level and cards, then "Try again" and "Desktop" both open the desktop. The text mentions only what was kept.
- Window 420, 166, 1080, 690. Headline 44 px, TR "İmlecin dondu." / EN "Your cursor froze." Line 28 px, TR "Yeni oyun 1. seviyeden başlar." / EN "A new run starts from level 1."
- Left box 456, 366, 496, 300: TR "Sende kalan" / EN "What you keep" (#146F42): coins, coins from this level, files, upgrades.
- Right box 968, 366, 496, 300 on #EADFFB: TR "Hansette'nin aldığı" / EN "What Hansette took" (#4A1470): card icons, card count, TR "3. seviyedeki yerin" / EN "Your place in level 3".
- Green button 1080, 732, 384, 96: TR "Yeniden dene" / EN "Try again" calls `LoadSavedLevel`, so level 1 starts at once.
- White button 456, 754, 440, 68: TR "Yükselt (3125 coin)" / EN "Upgrade (3125 coins)" opens the desktop.
- `Lose` must copy the card mask before `ResetRun`, or the right box will be empty. `LastEarned` is this level only, so do not label it as the whole run.
- Why: the player finds out later, on the desktop, that the run is gone. That feels like a bug.

## P1: the player understands, but slowly or with doubt

**6. Virus meter in percent.** `RunHud.Update`; `PermissionPanel.ShowVirus`
- Now: the level 4 capture reads "Virus 5.5 > 5.75" next to a five-block bar that is already full.
- Percent = `4 + LevelIndex * 16 + Corruption * 4`, clamped to 96. Four levels and 11 cards give exactly 96. Each block is 20%.
- HUD plate 1336, 1029, 368, 46. Blocks 32x32 from x 1440, step 36. Filled #B768FF, empty #3A2A55. Label TR "Virüs" / EN "Virus" 28 px, number 26 px.
- Card window: TR "Virüsün payı: %76 > %80" / EN "Virus share: 76% > 80%". The label is 380 px wide and the TR text needs about 406 at 32 px: make it 440 wide and keep its right edge.
- First card only, `Notify`: TR "Her kart virüse biraz daha yer verir." / EN "Every card gives the virus more room."
- Why: a share out of 100 needs no lesson; 5.75 of nothing does.

**7. One health display.** `Canvas.prefab`, HUD bar; `UI/IngameUIManager.cs`, `SetHealth`
- Heart 38, 1051 (centre), number 66, 1032, 96, 38 at 32 px, bar 184, 1034 right beside it with a 10 px gap. One block is 5 health and the bar grows with max health (2.2 px per point), so number and bar read as one gauge.
- Below 30: the bar changes colour and the heart beats. Also show the heart for 1 s near the cursor on each hit, because eyes are on the cursor.
- Why: number and bar look like two different values today.

**8. Remove the level-wide enemy counter.** `IngameUIManager.RefreshEnemyText`; `Canvas.prefab`, Enemies button
- Fix 1 shows the room count. Now the button reads "26/33" in a room with three enemies, and "1/33" through the whole boss fight.
- Card slots move to 740, 1028, 46, 46, step 50. Eleven cards end at x 1286, clear of the virus plate.

**9. Result window.** `Canvas.prefab` Result; `UI/ResultWindow.cs`, `OnEnable`. Mock: `ui_result.png`
- Window 420, 166, 1080, 690. Hansette's face 456, 258, 330, 330. Headline 44 px, TR "1. seviye temiz." / EN "Level 1 is clean." Line 28 px, TR "Virüs hâlâ içeride. Sırada 2. seviye var." / EN "The virus is still inside. Level 2 is next."
- Three rows 820, 380, 640, 56, step 62: coins from this level, total coins, files N / 4. Below: TR "Kartların seninle geliyor" / EN "Your cards come with you" and the icons.
- Green button TR "Seviye 2'ye gir" / EN "Enter level 2" calls `LoadSavedLevel`. White button TR "Masaüstü ve yükseltmeler" / EN "Desktop and upgrades".
- After level 4 use one button to the ending: TR "Masaüstüne dön" / EN "Back to the desktop".
- Do not write that the photo is back. Hansette promises it for winning, and files come from the file room, not the guardian.
- Why: this is the reward moment, and it is the smallest window in the game.

**10. Pause window with cards and settings.** `Canvas.prefab` Pause; `UI/MuteToggle.cs`, `ScreenShakeToggle.cs`; `Effects/GameFeel.cs`. Mock: `ui_pause.png`
- Window 420, 131, 1080, 760. Card slots 76x76, step 84, six per row, 11 in all. Hover or focus opens the detail box 456, 441, 496, 300 with effect and price.
- Settings at x 996: volume slider, screen shake, language, and a separate switch TR "Parlama ve bozulma" / EN "Flashes and glitches". `Glitch.Kick` depends on the shake switch today; someone may want one without the other.
- Leave note: TR "Çıkarsan coin'lerin ve kartların kalır. Seviye baştan başlar." / EN "If you leave, you keep your coins and cards. The level starts over."
- That note is true only while the game stays open. `Bank` saves coins and upgrades, not level or cards, so closing the game ends the run without a word. See the open questions.
- Why: with six or more small icons nobody remembers what each card does.

**11. Door badges drawn like the rest.** `Map Generation/Door.cs`, `DrawMarker`
- Replace the 17x17 bitmap with sprites, 108x108 px (1 world unit): backing #0F1436, 6 px rim in the colours of fix 3, icon 74 px. Label plate 44 px high, 28 px white text: next to the badge on top and bottom doors, under it on side doors.
- Labels TR / EN: Savaş / Fight, Geri / Back, Anahtar / Key, Dosya / File, Kart / Card, 3 kat coin / 3x coins, Bekçi / Guardian; locked: Önce anahtar / Key first.
- Why: they are the only pixel art on screen, and the game is not pixel art. A plus sign does not say "card".

**12. Shop.** `UI/RecoveryDesktop.cs`, `Shop` and `ShopRow`
- Use the finished `shop_*` icons: 56x56, local x -286. Title and description move right to start at local x -248; description width becomes 392.
- Shorten TR `shop.restore.about` to "Ölünce bir kez geri dön" so it fits there. Check the rest in a Turkish capture.
- Row height 69, step 75 (now 75 and 81). The last row then ends 47 px above the window's bottom edge instead of 14.
- Coin: `coin_kb` draws about 30 px inside its 86 px box. Use `shop_coin` at 64x64.
- Why: rows differ only by text today, and the icons are already in the project.

**13. Contrast.** 4.5:1 is the target for all of these (XAG 102)

| Element | Measured | Fix | After |
|---|---|---|---|
| Coins, levels 1 / 2 | 3.48 / 3.91 | text #0A0014 | 5.90 on blue, 5.25 on pink |
| Desktop clock, levels 1 / 4 | 3.48 / 3.91 | text #0A0014 | same plates |
| Enemies, level 1 | 3.94 | removed by fix 8 | |
| Desktop icon labels | 2.09 to 2.12 | white on a #0A0014 plate, 85% opaque, 6 px padding | re-measure |

**14. Play button and missing art.** `RecoveryDesktop.Launcher`; `Virus/UiKit.cs`, `Picture`
- Slice border L48 B52 R48 T44 (now 40 on every side), or the painted corners stretch.
- If a sprite is missing, `Picture` leaves a white box, and a white label on it disappears. Fall back to #1E7A1E for buttons and hide other pictures.

**15. One voice and one window style.** `RecoveryDesktop.Toast`; `RunHud.Build`; `Canvas.prefab`
- Hansette speaks in a purple window on the desktop and an MSN window in the arena. Use the arena one (560x176) in both.
- Pause, result and game over use a different font and paper from the card window. Use paper #F2F1E4, ink #13264E, the HUD font and the frame of the current level.
- Why: this is a direct cause of the "disconnected" feeling.

**16. Explain the blunt cut.** `Virus/RoomLayout.cs`, `Cross`
- The first time a window blunts a stroke, `Notify`: TR "Pencereler kesiğini köreltir. Etrafından dolaş." / EN "Windows blunt your cut. Go around them."
- Why: the cursor turns grey for 0.35 s and nothing says why.

## P2: polish and safety

**17. Hansette message.** `RunHud.Build`: name and text both start at x 1502 (now 1520 and 1502). The X looks clickable and is not: make it close the message or remove it.
**18. Words.** `TextTable.asset`: use "Seviye" everywhere (now "Bölüm" and "Seviye"); one term for reroll, TR "Kartları yenile" / EN "Reroll cards"; "Sıraç_22" in both languages (EN has "Sirac_22").
**19. Small text.** The chat is 15 px. Use 18 px or more (XAG 101).
**20. Growth room.** EN boss goals 2 and 3 fit 510 px now but not with 30% longer text. Turn on auto-size, 20 to 26 px. Three of the longest lines in fix 1 also fit only without that margin; do the same there, 24 to 30 px.
**21. Screen shapes** (calculated, not rendered)
- 16:10: side doors stay visible. Pass.
- 21:9: neighbouring rooms show beside the arena, and the Recycle Bin falls off the desktop. Mask the arena beyond 9 world units; place desktop icons from the visible height.
- 21:9: `DesktopSwarm` is not scaled while the desktop is (0.80). Apply the same factor in `FitDesktop`.
- 4:3: side door badges are off screen. Fit the camera to width below 16:10.

## Order of work
Fixes 1, 2, 3 and 8 belong together, since they share one HUD layout. Then 4. Then 5, 9 and 10, which share one window. Then the rest.

## Open questions for the artist
1. Should the virus meter change the game? Today cards add rot to the floor and raise the number, nothing else. Recommended: keep it as a clear display now and decide with game design later.
2. Should a run survive closing the game? Recommended: yes, save level and cards. This changes the save format. Otherwise the pause window must warn about it.
3. "Try again" straight into level 1, or by way of the desktop? Recommended: straight in, with the upgrade button beside it.

## Not checked
- Pause, game over, settings, Start menu and ending were read in code, not seen.
- No Turkish capture, no real 16:10 or 21:9 render, no level 4 boss capture.
- The desktop captures predate the final art import, so launcher and desktop need new ones.
- The mocks are still images: motion, hover and focus are not shown. The other four art skills have not reviewed them.
