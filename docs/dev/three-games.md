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
| `Triforge/Host/FirstQuest` (new) | the remake: The Legend of Zelda's first quest on A Link to the Past's engine, from [Link to the First](https://github.com/cloudhaacker/Link-to-the-First) (MIT) |
| `Triforge` | the same window, clock, sound output, menus, second screen and touch buttons for the three |

## Which ROMs

A cartridge is known by its CRC-32 without its header (`NesRom.Known`). Any other is told by what is in it (`NesTables`): the program is cut in
pieces, `NesTables.bin` has the place, the kind and a hash of each (made by `tools/nes/tables.py`; no byte of a cartridge is in it).

- Every table where the USA's version has it: played. What differs in it (words, letters, colours, a map) is that version's own.
- Tables that have moved (a later revision, whose code is a few bytes longer): found by their hashes, laid out where the games look for them. A table of
  addresses is put back with what it points at, and must then have the hash it should.
- One that is not found: refused, with a sentence that says so.

Checked with the USA's Zelda II built from its disassembly, six more built with a few bytes of code added in one of their banks (five are played, their tables then the
same to the byte; the one in the bank that is always there is refused), and the Russian translations. Not checked with a real cartridge of Europe or of the
later revision of the USA's Legend of Zelda.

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

## The relief

*Options, HD effects*: *3D relief* and *Glow and miniature* are two passes of `Screen.fx`, for the three games, off by default (`HdSettings.UhdRelief`, `DioramaFocus`).
The relief goes right after the filter, before the water, the lights and the clouds: their soft edges are no slopes. The light map's alpha says a character
(hardly touched: a face is a few pixels), what is over Link, and the sky far behind a place of Zelda II (left flat).

## The remake

`--first-quest FILE.nes` with A Link to the Past's data in `--assets`: the launcher does so when a profile of The Legend of Zelda has *How it plays* on the remake. Its game
files are in `saves/zelda1-remake`; the other game's achievements rest. It needs a ROM whose tables have not moved (`NesRom.AsIs`).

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
