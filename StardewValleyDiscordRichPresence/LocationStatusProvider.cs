namespace StardewValleyDiscordRichPresence;

// Выносим формирование статусов локаций в отдельный класс,
// чтобы упростить их добавление и дальнейшую поддержку.
internal static class LocationStatusProvider
{
    // Получаем сообщения для обозначения локаций
    internal static string GetLocationStatus(string locationName)
    {
        return locationName switch
        {
            "FarmHouse" => "Отдыхает дома.",
            "Farm" => "Занимается фермой.",
            "BusStop" => "На автобусной остановке.",
            "Town" => "Гуляет по городу.",
            _ => "Исследует долину."
        };
    }
}