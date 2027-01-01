using StardewValleyDiscordRichPresence.Models;

namespace StardewValleyDiscordRichPresence.Providers;

// Выносим формирование статусов локаций в отдельный класс,
// чтобы упростить их добавление и дальнейшую поддержку.
internal static class LocationStatusProvider
{
    private static readonly Dictionary<string, LocationInfo> LocationStatuses = new()
    {
        { "FarmHouse", new("Отдыхает дома.", "farmhouse") },
        { "Farm", new("Занимается фермой.", "farm") },
        { "BusStop", new("На автобусной остановке.", "busstop") },
        { "Town", new("Гуляет по городу.", "town") },
        { "Beach", new("Отдыхает на пляже.", "beach") }
    };
    
    // Используем для локаций, отсутствующих в словаре
    private static readonly LocationInfo DefaultLocation =
        new("Исследует долину.", "default");
    
    // Получаем описание активности и ключ изображения по названию локации.
    internal static LocationInfo GetLocationInfo(string locationName)
    {
         return LocationStatuses.GetValueOrDefault(locationName, DefaultLocation);
    }
}