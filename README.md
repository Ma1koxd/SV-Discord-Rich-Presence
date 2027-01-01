<h1 align="center">Stardew Valley Discord Rich Presence</h1>

<p align="center">
  <img src="docs/images/locations.png" alt="The farmhouse, farm, bus stop, town, beach and valley">
</p>

<p align="center">
  <strong>English</strong> · <a href="docs/README.ru.md">Русский</a>
</p>

This [SMAPI](https://smapi.io/) mod shows your farmer’s location and the in-game date and time on your Discord profile. Your status updates when you change locations and as the in-game clock advances. Choose whether to show the season or the weather next to the date.

<p align="center">
  <img src="docs/images/discord-menu-en.png" width="48%" alt="In the main menu. Choosing a save.">
  <img src="docs/images/discord-farmhouse-en.png" width="48%" alt="Resting at home. Spring, Day 16, Year 1 at 06:00. Rain icon.">
</p>

<p align="center">
  <img src="docs/images/discord-farm-en.png" width="48%" alt="Working on the farm. Spring, Day 16, Year 1 at 06:00. Rain icon.">
  <img src="docs/images/discord-beach-en.png" width="48%" alt="Relaxing at the beach. Rain, Day 16, Year 1 at 06:50. Spring icon.">
</p>

The farmhouse, farm, bus stop, Pelican Town and beach each have their own artwork and caption. Everywhere else, Discord shows a valley landscape with the caption “Exploring the valley.” Returning to the title screen restores the main menu status.

**Your status follows the game language.** The mod supports English and Russian. If you play in another language, SMAPI uses English for the mod’s captions. Season and location names come directly from the game.

## Installation

Tested on Windows 11 with Stardew Valley 1.6.15 and SMAPI 4.5.2. The [manifest](StardewValleyDiscordRichPresence/manifest.json) lists SMAPI 4.0.0 as the minimum version.

1. Install [SMAPI](https://smapi.io/) and open the [Discord desktop app](https://discord.com/download).
2. Download the mod ZIP from [Releases](https://github.com/Ma1koxd/SV-Discord-Rich-Presence/releases). If a build isn’t available yet, [build it from source](#build-from-source). GitHub’s `Source code (zip)` archive doesn’t include the compiled DLLs.
3. Extract the mod ZIP into the `Mods` folder in your Stardew Valley directory. Check the resulting folder layout.

   ```text
   Mods/
   └── StardewValleyDiscordRichPresence/
       ├── manifest.json
       ├── StardewValleyDiscordRichPresence.dll
       ├── DiscordRPC.dll
       └── i18n/
           ├── default.json
           └── ru.json
   ```

4. Launch Stardew Valley through SMAPI. Look for `Successfully connected to Discord!` in the console, then load a save and check your Discord profile.

## Configuration

After the first launch, close the game and open `Mods/StardewValleyDiscordRichPresence/config.json`. Save your changes and restart the game.

`TextMode` controls what appears next to the date.

- `"Season"` (default) shows the season. In the farm screenshot, the text says “Spring” and the umbrella indicates rain.
- `"Weather"` shows the weather. In the beach screenshot, the text says “Rain” and the pink flower represents spring.

Set `"ShowSmallImage": false` to hide the icon.

| `TextMode` | `ShowSmallImage` | Discord status line | Small icon |
| --- | --- | --- | --- |
| `"Season"` | `true` | Spring, Day 16 \| Year 1 \| 06:00 | Blue umbrella |
| `"Weather"` | `true` | Rain, Day 16 \| Year 1 \| 06:00 | Pink flower |
| `"Season"` | `false` | Spring, Day 16 \| Year 1 \| 06:00 | Hidden |
| `"Weather"` | `false` | Rain, Day 16 \| Year 1 \| 06:00 | Hidden |

In `"Season"` mode, a green umbrella replaces the blue one during green rain.

### Default settings

```json
{
  "ShowDetails": false,
  "LogLocationChanges": false,
  "LogTimeChanges": false,
  "TextMode": "Season",
  "ShowSmallImage": true
}
```

The first three options control SMAPI console messages. Discord keeps updating even with all three turned off.

- `ShowDetails` prints the mod name, version and author on separate lines at startup.
- `LogLocationChanges` logs your farmer’s name, the locations you leave and enter, and the new status.
- `LogTimeChanges` logs the previous and current time whenever the in-game clock advances.

## Missing status or icon

- Run the Discord desktop app on the same computer as the game. The browser version alone won’t work.
- If the mod connects but friends can’t see your status, check your [Discord activity sharing settings](https://support.discord.com/hc/en-us/articles/7931156448919-Activity-Sharing-on-Discord-FAQ).
- After loading a save, search the SMAPI log file (`SMAPI-latest.txt`) for `Small image key`. If you see `None`, check that `ShowSmallImage` is set to `true`.

## Build from source

Install Stardew Valley, SMAPI and a .NET SDK that can target `net6.0`. Run this command from the repository root.

```sh
dotnet build StardewValleyDiscordRichPresence.sln -c Release -p:EnableModDeploy=false
```
