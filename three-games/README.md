**What this changes:** a profile now plays the game of its ROM: *A Link to the Past*, *The Legend of Zelda* (1986) or *Zelda II*. Same launcher, same menus, same wide picture, same lower screen, same HD effects for all three.

Hey! 👋 This one is a bit bigger than my last PR, so grab a coffee.

It isn't an emulator bolted on the side. Both NES games run as C# next to your engine, and read their maps, texts and music from the player's own `.nes` file. A Link to the Past keeps its own path: I compared it with your 1.10.1 release (before moving it onto `main`) at the lake and in Kakariko, with the HD effects and with Original pictures, and every pixel was the same. (The animated parts come out in one of two states from one start to the next, in your release too. Mine gives the same two.)

It's on top of your newest `main` (490b1d6), so there should be nothing to merge by hand.

## What it looks like

The whole look is one line in the options: **Classic**, **Modern**, **Modern HD** or **UHD 3D**. Every picture here is the game running, in Russian because that's what I play.

![The Legend of Zelda in the four styles](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda1-styles.jpg)

![Zelda II in the four styles](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda2-styles.jpg)

The new land isn't a texture pack. The cartridge says where the cliffs, trees and water are, and the program paints them. There isn't a single picture from the games in the repo.

**The Legend of Zelda**, with its map on the lower screen. Clouds cover what Link hasn't seen yet:

![The coast, with the map below](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda1-coast-map.jpg)

**Zelda II**, at night and in the forest. The hearts and counters sit on one screen only, and the Start menu can live on the third tab:

![A night field, with the spells below](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda2-night.jpg)

![The forest, with the Start menu below](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda2-forest-start-menu.jpg)

<details>
<summary>More pictures</summary>

![Zelda II's overworld](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda2-overworld.jpg)

![The great palace](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda2-palace-map.jpg)

![Level 1's island, with the Start menu](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda1-island-start-menu.jpg)

![The waterfall, with the items](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/zelda1-waterfall.jpg)

A Link to the Past in UHD 3D:

![Lake Hylia in relief](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/alttp-lake.jpg)

The first quest on A Link to the Past's engine:

![The remake's first screen](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/remake.jpg)

The launcher's Game data page (this one is the page rendered with sample data):

![Game data with the three games](https://raw.githubusercontent.com/Krystovirus/Triforge/5d3a0549d8a5a1fb7ecb7f060686ba9083cc1a32/three-games/launcher.png)

</details>

## What's in it

- **The Legend of Zelda**: both quests, neighbouring screens on the sides of a wide picture, 40 achievements. There's also a *Remake* button that plays the first quest on A Link to the Past's engine.
- **Zelda II**: the level goes on past both sides of the screen, with its enemies. The whole overworld is painted anew, and there are 34 achievements.
- **Both**: save states, going back in time, touch, controllers, backups, and their own save folders (same idea as Parallel Worlds).
- **For all three games**: the Start menu as a choice on the lower screen's third tab, and two new effects, *3D relief* and *Glow and miniature*. The effects are off by default.
- **ROM versions**: known cartridges go by CRC. Any other is checked table by table against a list of hashes, so revisions and translations can work. If something the game needs isn't there, the launcher says no instead of playing it half right.
- **Russian** is complete again, 2429 strings, with the ones added since 1.10.0. The other languages have about 530 new ones to do.

Mods, the GD Editor, the Randomizer and multiplayer stay with A Link to the Past.

## Where the code comes from

- The Legend of Zelda: [LOZ_Sharp](https://github.com/jlennox/LOZ_Sharp), Apache-2.0
- Zelda II: translated by a script (`tools/zelda2`) from [z2disassembly](https://github.com/FiendsOfTheElements/z2disassembly), CC0. That's 38k of the added lines, so please don't read them one by one 😄
- The remake and the NES sound: [Link to the First](https://github.com/cloudhaacker/Link-to-the-First) by cloudhaacker, MIT

All of them are in `THIRD-PARTY-NOTICES.txt`. `docs/dev/three-games.md` explains how the parts fit together.

## What I checked

- Played on a Retroid Pocket Duo: all three games, with both screens in use and saves from earlier builds.
- Zelda II next to the original program, with random buttons, comparing memory, screen and save after every frame: 72 runs including the great palace and the east, no difference.
- The Legend of Zelda under random play, and save states in both games. A state in The Legend of Zelda played on slightly differently in about 1 try of 70.
- The new shaders compile for desktop and for OpenGL ES.
- The launcher with the Russian ROMs of all three games, the USA A Link to the Past, a USA Zelda II program built from the disassembly, altered ones and a broken one.

And what I didn't:

- A full `dotnet build Triforge.sln`. I built the game, the launcher's core and the Android code against the libraries of your release.
- The Android app at 490b1d6. That commit alone stops it for me: `PlayerFolder` in `LauncherGate.cs` is in both Triforge.Game and the launcher's core. With that one line changed on my side it builds. I left your file as it is. The build played on the Retroid is from one commit earlier (35647b8), with the same changes.
- A real European or Rev 1 cartridge. I only had test ones I made myself.
- Windows and macOS.

UHD 3D at 2160p costs about four times what 1080p does, so it's really for a good graphics card.

I know it's a lot to take in at once. The commits go part by part, and I'm happy to split it into smaller PRs if that's easier for you.

## Copyright

- [x] This holds no ROM and nothing taken out of the game (graphics, music, sounds, maps, texts), even changed.
- [x] It is my own work, or work whose license allows it, named in `THIRD-PARTY-NOTICES.txt`.
