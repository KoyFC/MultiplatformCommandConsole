# MultiplatformCommandConsole
Command Console made in Unity

## Requirements

✅ Done
🟡 In progress
⬜ Pending

### Basic (50 %)

| Status | Feature | Description | % |
| --- | --- | --- | --- |
| 🟡 | Command Console | The player uses the system through a console with UI (`KommandConsole`) | 10 % |
| ✅ | Command definitions as Scriptable Objects | Each command is a `KommandDefinition` with a unique name that acts as its id (`tp`, `weather`…), aliases (`tp` = `teleport`) and a description | 8 % |
| 🟡 | Command Attribute `[Kommand("<id>")]` | C# attribute applied to a static method that links it to an SO by id. The method must take a `KommandContext` | 5 % |
| ⬜ | Attribute Linker | Links each method to its SO by turning it into a delegate. Two methods with the same id are an error that cancels the build | 8 % |
| ⬜ | Command Context | Passes the arguments to the method and provides the `Reply` and `Error` channels | 5 % |
| 🟡 | Tokenizer & Parsers | Splits the input into tokens and converts each argument to the type defined in the SO | 7 % |
| ⬜ | Automatic SO Registering | A new SO can be used in the console without registering it by hand | 7 % |

### Bonus (40 %)

| Status | Feature | Description | % |
| --- | --- | --- | --- |
| ⬜ | Minecraft-like targeting | `@s` (executor), `@p` (nearest player), `@r` (random player), `@a` (all players), `@e` (all entities). Entities are defined explicitly so objects aren't moved by accident (for example, children in a hierarchy) | 12 % |
| ⬜ | Relative coordinates | Coordinates relative to the executor with `~`: `tp @s ~ ~1 ~` moves the player up 1 unit on Y | 5 % |
| ⬜ | Help | `help` lists the commands and `help <command>` shows the description and syntax | 5 % |
| ⬜ | Command history | `↑` and `↓` cycle through previous commands | 5 % |
| ⬜ | Autocomplete | `Tab` completes the command name and, if pressed again, cycles through the matches | 5 % |
| ⬜ | Target filtering | Filters by Unity tag and GameObject name: `[tag=Enemy]`, `[name=Zombie]` | 8 % |
