using StardewValleyDiscordRichPresence.Models;

namespace StardewValleyDiscordRichPresence.Providers;

// Выносим формирование статусов локаций в отдельный класс,
// чтобы упростить их добавление и дальнейшую поддержку.
internal static class LocationStatusProvider
{
    private static readonly Dictionary<string, LocationInfo> LocationStatuses = new()
    {
        { "FarmHouse", new("location.farmhouse", "farmhouse") },
        { "Farm", new("location.farm", "farm") },
        { "BusStop", new("location.bus-stop", "busstop") },
        { "Town", new("location.town", "town") },
        { "Beach", new("location.beach", "beach") }
    };
    
    // Используем для локаций, отсутствующих в словаре
    private static readonly LocationInfo DefaultLocation =
        new("location.default", "default");
    
    // Получаем описание активности и ключ изображения по названию локации.
    internal static LocationInfo GetLocationInfo(string locationName)
    {
         return LocationStatuses.GetValueOrDefault(locationName, DefaultLocation);
    }
}