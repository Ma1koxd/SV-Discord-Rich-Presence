using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod
{
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        string modName = "Stardew Valley Discord Rich Presence";
        string modVersion = "0.1.0";
        
        Monitor.Log(modName, LogLevel.Info);
        Monitor.Log(modVersion, LogLevel.Info);
    }
}