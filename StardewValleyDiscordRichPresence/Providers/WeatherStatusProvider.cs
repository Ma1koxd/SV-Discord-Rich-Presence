using StardewValley;

namespace StardewValleyDiscordRichPresence.Providers;

internal static class WeatherStatusProvider
{
    // Сопоставляем игровые идентификаторы погоды с русскими названиями.
    private static readonly Dictionary<string, string> WeatherNames = new()
    {
        { Game1.weather_sunny, "Солнечно" },
        { Game1.weather_rain, "Дождь" },
        { Game1.weather_green_rain, "Зелёный дождь" },
        { Game1.weather_debris, "Ветрено" },
        { Game1.weather_lightning, "Гроза" },
        { Game1.weather_snow, "Снег" },
        { Game1.weather_festival, "Фестиваль" },
        { Game1.weather_wedding, "Свадьба" }
    };

    // Получаем локализованное название погоды по её игровому идентификатору
    internal static string GetWeatherName(string weather)
    {
        return WeatherNames.GetValueOrDefault(weather, "Неизвестная погода");
    }
}