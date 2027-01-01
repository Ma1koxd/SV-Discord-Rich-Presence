namespace StardewValleyDiscordRichPresence.Config;

internal class ModConfig
{
    // Включает/выключает подробный вывод информации о моде при запуске.
    public bool ShowDetails { get; set; } = false;
    // Включает/выключает подробный вывод информации о смене локации.
    public bool LogLocationChanges { get; set; } = false;
    // Включает/выключает подробный вывод информации об изменении времени.
    public bool LogTimeChanges { get; set; } = false;
    // Определяет, что отображается в тексте статуса Discord -> сезон или погода.
    public TextMode TextMode { get; set; } = TextMode.Season;
    // Включает/выключает отображение маленькой картинки в Discord.
    public bool ShowSmallImage { get; set; } = true;
}