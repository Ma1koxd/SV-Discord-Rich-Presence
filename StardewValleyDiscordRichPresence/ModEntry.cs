using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod
{
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        LogModInfo(true);
    }

    // Выводим все данные о моде в консоль
    private void LogModInfo(bool showDetails)
    {
        // Получаем данные из манифеста, чтобы не дублировать их в коде.
        string modName = ModManifest.Name;
        string modVersion = ModManifest.Version.ToString();
        string modAuthor = ModManifest.Author;

        if (showDetails) 
        {
            Monitor.Log($"Mod: {modName}", LogLevel.Info);
            Monitor.Log($"Version: {modVersion}", LogLevel.Info);
            Monitor.Log($"Author: {modAuthor}", LogLevel.Info);
        } 
        else 
        {
            Monitor.Log($"{modName} v{modVersion} by {modAuthor}", LogLevel.Info);
        }
    }
}