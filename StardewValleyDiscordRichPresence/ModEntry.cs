using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod
{
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        // Получаем данные из манифеста, чтобы не дублировать их в коде.
        string modName = ModManifest.Name;
        string modVersion = ModManifest.Version.ToString();
        string modAuthor = ModManifest.Author;
        
        Monitor.Log($"Mod: {modName}", LogLevel.Info);
        Monitor.Log($"Version: {modVersion}", LogLevel.Info);
        Monitor.Log($"Author: {modAuthor}", LogLevel.Info);
        Monitor.Log($"{modName} v{modVersion} by {modAuthor}", LogLevel.Info);
    }
}