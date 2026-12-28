# Translating Triforge

The launcher and the menus Triforge adds to the game (the options, the pause menu, the achievements...) can be in your
language. Any player can do it: a whole language is **one text file** to fill in, with nothing to program.

| Translated | Not translated |
|---|---|
| The launcher | The game's own dialogues: they are Nintendo's, and come from your ROM. For them, play the French or the German version of the game. |
| The options, with their explanations | The texts of the mods: each mod has its author's |
| The pause menu, the achievements, the names of the places on the map | The GD Editor and the news |

## 1. Take the file
All the files are in [src/Triforge/Languages](https://github.com/Lejiww/Triforge/tree/main/src/Triforge/Languages).

- **Your language is not there**: take `Triforge.pot`, and rename it with the code of your language and `.po` at the end:
  `es.po` for Spanish, `it.po` for Italian, `pt-BR.po` for the Portuguese of Brazil.
- **It is there, but not complete or not right**: take its file.

## 2. Fill it in
With [Poedit](https://poedit.net), a free program made for these files, or with any text editor. Each text comes with
the place where it is shown, the English, then yours:
```
#. the pause menu
msgid "Return to title screen"
msgstr "Volver a la pantalla de título"
```
- At the top of the file, write the name of your language as its speakers write it: `"X-Name: Español\n"`. It is the name
  shown in the settings.
- `{0}` and `{1}` are filled in by Triforge, with a name or a number. Keep them; they can change places in the sentence.
- `{0} mod` is for one, `{0} mods` for several.
- `\n` is a new line: keep it where the English has one.
- Leave empty what you do not know: it is shown in English.
- Buttons and names of options have little room: short words are best.

The game's menus have the letters of the languages of Europe written as English is, accents included, Turkish's, and Cyrillic.
In other alphabets (Greek, Japanese...), only the launcher can be translated for now.

## 3. Try it
Drop your file on the launcher's window: it changes at once, and so do the game's menus the next time you press **Play**.
After each correction, drop it again. **Settings**, **Language** shows which language is used, and takes your file away.

## 4. Share it
Send it, and the next version of Triforge has it, with your name in the thanks:
- on GitHub, a pull request that puts the file in `src/Triforge/Languages`;
- or simply the file, in a message on Discord or in an issue on GitHub.

When a new version of Triforge has new texts, they are added to every language's file, empty: until someone translates
them, they are shown in English.
