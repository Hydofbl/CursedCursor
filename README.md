# Cursed Cursor

![Cursed Cursor](Docs/cover.png)

A short roguelike played entirely with the mouse. A virus has locked your computer, and the only way to get your files back is to play its game and win. You never click to attack: sweep the cursor through the enemies and get out of the way before they hit back.

![Gameplay](Docs/gameplay.gif)

Made in 72 hours at [MağaraJam 2023](https://magarajam.com/jam/dashboard?filterBy=popular), where it placed in the top 50 of more than 400 games, and polished afterwards for itch.io.

* Play the jam version [here](https://hydofbl.itch.io/cursed-cursor).
* More of my games are on [itch.io](https://hydofbl.itch.io).

## Features

* Four levels with a key, an optional file and a locked guardian room in each
* Hunters that track your cursor before dashing and ranged enemies that circle you
* Permission cards that change combat and give the virus more control over the in-game desktop
* Recovered files that unlock a starter shield and an extra card for future runs
* A desktop, art and music that get more corrupted with every level
* English and Turkish

## Controls

| Input | Action |
|---|---|
| Move the mouse | Move and attack |
| Click | Launch a level, choose a card or decline access |
| Double-click | Open things on the desktop |
| Esc | Pause |

## Development

For the current work, open decisions and session notes, start with the [project board](Docs/production/BOARD.md).

Unity 6000.3.27f2, Universal Render Pipeline (2D).

* Start from `Assets/Scenes/MainMenuScene`. A level scene can also be played on its own.
* **Cursed Cursor > Quick Test** runs the levels with fewer enemies.
* **Cursed Cursor > Build for Web** and **Build for Windows** create the zip files for itch.io in `Builds`.

## Credits

* Game design: Oğuzhan Hüseyin Kayalı
* Art: Yaren "Ada" Çetinkaya
* Code: Hidayet Furkan Birel
* Sound effects include CC0 recordings by [Kenney](https://www.kenney.nl)
* Font: [DejaVu Sans](https://dejavu-fonts.github.io)

## License

The code is under the [MIT License](LICENSE).
