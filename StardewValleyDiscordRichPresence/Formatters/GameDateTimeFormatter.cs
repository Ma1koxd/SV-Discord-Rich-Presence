using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence.Formatters;

internal static class GameDateTimeFormatter
{
    // Форматируем игровое время в виде ЧЧ:ММ
    internal static string FormatGameTime(int timeOfDay)
    {
        int hours = (timeOfDay / 100) % 24;
        int minutes = timeOfDay % 100;

        return $"{hours:d2}:{minutes:d2}";
    }
    
    // Форматируем дату и время с учётом выбранного текста статуса
    internal static string FormatGameDateTime(ITranslationHelper translation, 
        string displayText, 
        int dayOfMonth, 
        int year, 
        int timeOfDay
        )
    {
        return translation.Get("game.date-time", new
        {
            displayText = displayText,
            day = dayOfMonth,
            year = year,
            time = FormatGameTime(timeOfDay)
        });
    }
}