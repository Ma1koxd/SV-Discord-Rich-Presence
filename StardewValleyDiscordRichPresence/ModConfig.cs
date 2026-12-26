namespace StardewValleyDiscordRichPresence;

internal class ModConfig
{
    // Включает/выключает подробный вывод информации о моде при запуске.
    public bool ShowDetails { get; set; } = false;
    // Включает/выключает подробный вывод информации о смене локации.
    public bool LogLocationChanges { get; set; } = true;
    // Включает/выключает подробный вывод информации об изменении времени.
    public bool LogTimeChanges { get; set; } = false;
}