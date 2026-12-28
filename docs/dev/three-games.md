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
| Wide screen | yes | the neighbouring screens outside; dungeons keep their walls | the level goes on to both sides |
| Second screen, touch | yes | map, items | map, spells, levels |
| Third tab of the second screen: the Start menu, the achievements | yes | yes, 40 achievements of its own | with the game |
| Filters, speed | yes | yes | yes |
| Save states, rewind | yes | not yet | not yet |
| Mods, GD Editor, Randomizer, HD effects, multiplayer | yes | no: written for A Link to the Past's memory | no |

## Order

1. The launcher knows the three games. *(done for the first two; Zelda II's ROM is named, not played)*
2. The Legend of Zelda plays: picture, sound, controls, saves. *(done; its title screen and its story are still to make)*
3. Its wide screen, its second screen, its menus. *(done)*
4. Zelda II. Its logic is C# (`tools/zelda2/translate.py` makes `Triforge.Zelda2/Code/Zelda2Code.Bank*.cs` from the disassembly's text) and it
   builds; its picture, its sound and its memory are written by hand beside it. *Not run yet*: next it is played against a cartridge, compared
   frame by frame with the original program, then given its wide screen, its panel, its Start page and its achievements. Nothing uses it so far.
5. The three checked on Windows, Linux and Android, and the change proposed.
