namespace StardewValleyDiscordRichPresence;

// Выносим формирование статусов локаций в отдельный класс,
// чтобы упростить их добавление и дальнейшую поддержку.
internal static class LocationStatusProvider
{
    private static readonly Dictionary<string, string> LocationStatuses = new()
    {
        { "FarmHouse", "Отдыхает дома." },
        { "Farm", "Занимается фермой." },
        { "BusStop", "На автобусной остановке." },
        { "Town", "Гуляет по городу." }
    };
    
    // Получаем сообщения для обозначения локаций
    internal static string GetLocationStatus(string locationName)
    {
         return LocationStatuses.GetValueOrDefault(locationName, "Исследует долину.");
    }
}