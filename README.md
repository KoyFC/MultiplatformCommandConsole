# MultiplatformCommandConsole
Command Console made in Unity

## Requirements

✅ Done
🟡 In progress
⬜ Pending
🔍 Under consideration

### Basic (50 %)

| Status | Feature | Description | % | Commit | Date |
| --- | --- | --- | --- | --- | --- |
| ✅ | Command Console | The player uses the system through a console with UI (`KommandConsole`) | 10 % | [`f2be8ef`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/f2be8ef) | 2026-12-12 |
| ✅ | Command definitions as Scriptable Objects | Each command is a `KommandDefinition` with a unique name that acts as its id (`tp`, `weather`…), aliases (`tp` = `teleport`) and a description | 8 % | [`93908a0`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/93908a0) | 2026-12-11 |
| ✅ | Command Attribute `[Kommand("<id>")]` | C# attribute applied to a static method that links it to an SO by id. The method must take a `KommandContext` | 5 % | [`1fb4669`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/1fb4669) | 2026-12-11 |
| ✅ | Attribute Linker | Links each method to its SO by turning it into a delegate. Two methods with the same id are an error that cancels the build | 8 % | [`c3aff8a`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/c3aff8a) | 2026-12-12 |
| ✅ | Command Context | Passes the arguments to the method and provides the `Reply` and `Error` channels | 5 % | [`f8200e4`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/f8200e4) | 2026-12-12 |
| ✅ | Tokenizer & Parsers | Splits the input into tokens and converts each argument to the type defined in the SO | 7 % | [`9d57fd8`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/9d57fd8) | 2026-12-12 |
| ✅ | Automatic SO Registering | A new SO can be used in the console without registering it by hand | 7 % | [`24fe649`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/24fe649) | 2026-12-12 |

### Bonus (40 %)

| Status | Feature | Description | % | Commit | Date |
| --- | --- | --- | --- | --- | --- |
| ✅ | Minecraft-like targeting | `@s` (executor), `@p` (nearest player), `@r` (random player), `@a` (all players), `@e` (all entities). Entities are defined explicitly so objects aren't moved by accident (for example, children in a hierarchy) | 12 % | [`3387b98`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/3387b98) | 2026-12-12 |
| ✅ | Relative coordinates | Coordinates relative to the executor with `~`: `tp @s ~ ~1 ~` moves the player up 1 unit on Y | 5 % | [`39ef0ba`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/39ef0ba) | 2026-12-12 |
| ✅ | Help | `help` lists the commands and `help <command>` shows the description and syntax | 5 % | [`1b49870`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/1b49870) | 2026-12-12 |
| ✅ | Command history | `↑` and `↓` cycle through previous commands | 5 % | [`cdc389b`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/cdc389b) | 2026-12-12 |
| ✅ | Autocomplete | `Tab` completes the command name and, if pressed again, cycles through the matches | 5 % | [`f010b3c`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/f010b3c) | 2026-12-12 |
| ✅ | Target filtering | Filters by Unity tag and GameObject name: `[tag=Enemy]`, `[name=Red]`, `[tag!=Enemy]`. Several filters must all match (AND): `[tag=Enemy,name!=Red]` | 8 % | [`c52a365`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/c52a365) | 2026-12-13 |

### Extras

Features beyond the requirements.

| Status | Feature | Description | Commit | Date |
| --- | --- | --- | --- | --- |
| ✅ | Optional console modules | Input, history, autocomplete and word deletion are `KommandConsoleModule` components. Removing or disabling one only turns its feature off. The inspector shows a note saying what each one does | [`9ba36af`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/9ba36af) | 2026-12-12 |
| ✅ | Argument suggestions | Autocomplete also completes arguments with suggestions for their type: command names, `true`/`false`, and target selectors plus entity names. The matches show in a list that opens after a space and is navigated with `↑`/`↓` | [`36dea6e`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/36dea6e) | 2026-12-12 |
| ✅ | Prefab pool | `PrefabPool` reuses instances of any prefab instead of creating and destroying them. It is generic, creates itself on first use and ignores double releases | [`8560149`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/8560149) | 2026-12-23 |
| ✅ | Toon shader | URP shader with two flat tones and an outline. The stencil buffer keeps the outline on the silhouette and off the inside of the model | [`5d02a76`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/5d02a76) | 2026-12-23 |
| ✅ | Generated parameter constants | Writes the parameter names of each SO as constants (`AmmoParameters.Amount`), so the IDE autocompletes them and a renamed parameter is a compile error. The file is written atomically, and only when Unity loses focus and a name has changed, so renaming several causes a single recompile. It can be turned off in `Tools > Kommand` | [`1f479fc`](https://github.com/KoyFC/MultiplatformCommandConsole/commit/1f479fc) | 2026-12-23 |
| 🔍 | Fixed option suggestions | Suggestions for closed lists of values. Lists of data, like `weather clear\|rain\|thunder`, would be options set on the parameter in the SO. Lists that live in code, like the `gamerule` rules, would be a parameter type with its own parser and suggester | - | - |

## Credits

- **Dart Monkey**, **Super Monkey Fan Club** and **Super Monkey** models and textures (`Assets/_Project/Models/DartMonkey`): from *Bloons TD 6*, property of Ninja Kiwi. Used for educational purposes only. This project is not affiliated with or endorsed by Ninja Kiwi.
- **Cape** (`Assets/_Project/Models/DartMonkey/Cape.fbx`, `Cape_Diffuse.png`): extracted from [DBFZ - Piccolo](https://sketchfab.com/3d-models/dbfz-piccolo-b9bbfa932859462e9364544213c71e1f) on Sketchfab, a model from *Dragon Ball FighterZ*, property of Bandai Namco and Arc System Works. *Dragon Ball* is by Akira Toriyama / Bird Studio, property of Shueisha and Toei Animation. Used for educational purposes only. This project is not affiliated with or endorsed by any of them.
- **Noto Sans** (`Assets/_Project/Fonts`): font of the HUD numbers, under the SIL Open Font License 1.1.
- **Music** (`Assets/_Project/Audio/Music`): used for educational purposes only. This project is not affiliated with or endorsed by Ninja Kiwi or id Software.
  - `BloonsMainTheme.ogg`: main theme of *Bloons*, property of Ninja Kiwi.
  - `DoomE1M1.ogg`: *At Doom's Gate* by Bobby Prince, from *DOOM* (1993), property of id Software.
  - `AuraFarming.ogg`: loop cut from a downloaded "Piccolo aura farming song" file, author unknown.

## Packaging

For now all of Kommand lives in `Assets/_Project`. Before exporting it as a `.unitypackage` or UPM package:

- Move the Kommand scripts out of `Assets/_Project/Scripts/Kommand` into their own folder (`Assets/Kommand/Runtime` and `Assets/Kommand/Editor`).
- Add the `Kommand.Runtime` and `Kommand.Editor` assembly definitions.
- Change the default registry path (`DEFAULT_REGISTRY_PATH` in `KommandAssetPostprocessor`) so the registry is created outside `_Project`, in the user's `Assets` folder (UPM packages are read-only).
- Change the output path of the generated parameter names (`OUTPUT_PATH` in `KommandParametersGenerator`) for the same reason.
- Keep the game's example commands (`Echo`, `TimeScale`) out of the package, but include the built-in ones (`Kommand/Builtin`: `help`, `clear`).
