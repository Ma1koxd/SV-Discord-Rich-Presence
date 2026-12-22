using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod
{
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        LogModInfo(false);
    }

    // Выводим все данные о моде в консоль.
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
            string summary = GetModSummary(modName, modVersion, modAuthor);
            Monitor.Log(summary, LogLevel.Info);
        }
    }

    // Формируем строку со всей общей информацией
    private string GetModSummary(string name, string version, string author)
    {
        return $"{name} v{version} by {author}";
    }
}