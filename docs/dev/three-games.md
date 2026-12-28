# Three games, one Triforge

Goal: a profile plays **A Link to the Past**, **The Legend of Zelda** (1986) or **Zelda II: The Adventure of Link**, chosen by its
ROM, with the same launcher, menus, controls, wide screen, second screen, filters and saves. Not an emulator, not a mod: each
game's logic is C# in Triforge, its pictures, maps, text and music read from the player's own ROM.

## What stays as it is

A Link to the Past's path is not touched. Its engine, its API and its mods share one memory laid out as the SNES's
(`Ram`, about 270 files read it), so another game cannot run inside it. The two NES games get a path of their own beside it.

## The parts

| Part | Does |
| --- | --- |
| `Triforge.RomData/NesRoms.cs` | knows an NES cartridge whatever its header says: which game, which version |
| `Triforge.Launcher` | a game data says its game; the game is given the player's own `.nes` file as its data (`--assets`), which says which engine starts |
| `Triforge.Classic` (new) | what the two NES games share: the picture (wider than 256), the NES sound chip, the player's buttons, the state a save keeps |
| `Triforge.Zelda1` (new) | The Legend of Zelda: from [LOZ_Sharp](https://github.com/jlennox/LOZ_Sharp) (Apache-2.0), without its window, its drawing and its sound |
| `Triforge.Zelda2` (new) | Zelda II: written from [z2disassembly](https://github.com/FiendsOfTheElements/z2disassembly) (CC0), with what [z2rs](https://github.com/troyedwardsjr/z2rs) (MIT) found about the wide screen |
| `Triforge` | the same window, clock, sound output, menus, second screen and touch buttons for the three |

`LegendOfZeldaNESRecomp` is under PolyForm Noncommercial: nothing of it can be in an MIT project.

## What each game gets

| | A Link to the Past | The Legend of Zelda | Zelda II |
| --- | --- | --- | --- |
| Profiles, saves, backups, languages, controls | yes | yes | yes |
| Wide screen | yes | the neighbouring screens outside; dungeons keep their walls | the level goes on to both sides, with the enemies there; the whole map |
| Second screen, touch | yes | map, items | map, spells, levels |
| Third tab of the second screen: the Start menu, the achievements | yes | yes, 40 achievements of its own | yes, 34 of its own |
| Filters, speed | yes | yes | yes |
| HD water, light, cloud shadows, contact shadows | yes | yes, over a land painted anew | yes, over a map and places painted anew |
| Save states, going back in time | yes | yes | yes |
| Title, story | yes | read from the cartridge (`Zelda1/UI/TitleScreen.cs`) | the cartridge's own logic |
| Mods, GD Editor, Randomizer, multiplayer | yes | no: written for A Link to the Past's memory | no |

## The new pictures

*Options, HD effects, Original pictures* puts the pictures of 1986 and 1987 back. Without it nothing of the logic changes, only what is drawn:

- Where a cliff, a wood, water or a stone is comes from the cartridge's own maps; how it looks is painted by the program (`Triforge.Classic/Paint.cs`,
  `Zelda1/Art/LandArt.cs`, `Zelda2/Art/`). No picture is in the repository. Each place is painted once, those around it beside the game.
- The original's own tiles and sprites get their light, a grain and an outline (`ClassicPicture.Finish`).
- A game says what is water, what burns, where feet stand (`ClassicScene`); `ClassicHd` gives that to the shaders of A Link to the Past, unchanged.

## Zelda II's checks

`Zelda2Code.Bank*.cs` was played beside the original program, by random buttons, all of its memory, its screen and its save compared after each
frame: 100 games of 9000 frames, no difference. So were the great palace (its 55 areas, 60 games),
the east and the ending.

## States

`IClassicGame.TakeState` gives the whole game as bytes, `GiveState` puts it back; `zelda1-state10.sav` is the player's own, 0 to 9 are F1 to F10's.

- Zelda II is its memory, its screen and its registers. Its three game files are left as they are.
- The Legend of Zelda is made of objects: `Triforge.Classic/StateKeeper.cs` writes every object that can be reached from the game, field by field. A field that is
  not of the game (a picture worked out, the sound) is marked `[Unkept]`. Its chance is its own (`Dice`), so that a moment plays on as it did.
- `ClassicRewind` keeps one state a second and the buttons of each frame: a frame between two is played again up to there.

## Order

1. The launcher knows the three games. *(done)*
2. The Legend of Zelda plays: picture, sound, controls, saves. *(done)*
3. Its wide screen, its second screen, its menus. *(done)*
4. Zelda II, the same. *(done)*
5. The three checked on Windows, Linux and Android, and the change proposed.
