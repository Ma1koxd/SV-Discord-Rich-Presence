<h1 align="center">Stardew Valley Discord Rich Presence</h1>

<p align="center">
  <img src="docs/images/locations.png" alt="The farmhouse, farm, bus stop, town, beach and valley">
</p>

<p align="center">
  <strong>English</strong> · <a href="docs/README.ru.md">Русский</a>
</p>

This [SMAPI](https://smapi.io/) mod shows your farmer’s location and the in-game date and time on your Discord profile. The clock updates as time passes in Stardew Valley. Choose whether to show the season or the weather next to the date.

<p align="center">
  <img src="docs/images/discord-farmhouse.png" alt="Discord activity card showing the farmer at home on Summer 15, Year 1 at 06:10, with the summer icon in the corner.">
</p>

*This screenshot shows an earlier version. When the text shows the season, the icon now shows the weather.*

The farmhouse, farm, bus stop, Pelican Town and beach each have a distinct illustration and status. Other locations use a valley landscape with the caption «Исследует долину» (“Exploring the valley”). Returning to the title screen restores the main menu status.

Captions and weather descriptions are currently **in Russian**. Season and location names come from the game.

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
       └── DiscordRPC.dll
   ```

4. Launch Stardew Valley through SMAPI. Look for `Successfully connected to Discord!` in the console, then load a save and check your Discord profile.

## Configuration

After the first launch, close the game and open `Mods/StardewValleyDiscordRichPresence/config.json`. Save your changes and restart the game.

**By default, the text shows the season and the icon shows the weather.** `TextMode` controls the text next to the date. Set it to `"Weather"` to swap the two. Set `"ShowSmallImage": false` to hide the icon.

Here’s how the four combinations look on a rainy spring morning with the game in Russian.

| `TextMode` | `ShowSmallImage` | Discord status line | Small icon |
| --- | --- | --- | --- |
| `"Season"` | `true` | Весна, 16 число \| Год 1 \| 06:00 | Blue umbrella |
| `"Weather"` | `true` | Дождь, 16 число \| Год 1 \| 06:00 | Pink flower |
| `"Season"` | `false` | Весна, 16 число \| Год 1 \| 06:00 | Hidden |
| `"Weather"` | `false` | Дождь, 16 число \| Год 1 \| 06:00 | Hidden |

`Весна` means spring and `Дождь` means rain. Green rain has its own green umbrella icon.

### Default settings

```json
{
  "ShowDetails": false,
  "LogLocationChanges": true,
  "LogTimeChanges": false,
  "TextMode": "Season",
  "ShowSmallImage": true
}
```

The first three options control SMAPI console messages. Discord keeps updating even with all three turned off.

- `ShowDetails` prints the mod name, version and author on separate lines at startup.
- `LogLocationChanges` logs the locations you leave and enter.
- `LogTimeChanges` logs the previous and current time whenever the in-game clock advances.

## Missing status or icon

- Run the Discord desktop app on the same computer as the game. The browser version alone won’t work.
- If the mod connects but friends can’t see your status, check your [Discord activity sharing settings](https://support.discord.com/hc/en-us/articles/7931156448919-Activity-Sharing-on-Discord-FAQ).
- Look for `Small image key` in the SMAPI console after loading a save. If it says `None`, the mod didn’t select an icon. Check `ShowSmallImage`.

## Build from source

Install Stardew Valley, SMAPI and a .NET SDK that can target `net6.0`. Run this command from the repository root.

```sh
dotnet build StardewValleyDiscordRichPresence.sln -c Release -p:EnableModDeploy=false
```
