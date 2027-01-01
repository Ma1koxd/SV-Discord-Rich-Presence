using StardewValley;

namespace StardewValleyDiscordRichPresence.Providers;

internal static class WeatherStatusProvider
{
    // Сопоставляем игровые идентификаторы погоды с ключами переводов
    private static readonly Dictionary<string, string> WeatherKeys = new()
    {
        { Game1.weather_sunny, "weather.sunny" },
        { Game1.weather_rain, "weather.rain" },
        { Game1.weather_green_rain, "weather.green-rain" },
        { Game1.weather_debris, "weather.wind" },
        { Game1.weather_lightning, "weather.storm" },
        { Game1.weather_snow, "weather.snow" },
        { Game1.weather_festival, "weather.festival" },
        { Game1.weather_wedding, "weather.wedding" }
    };

    // Получаем ключ перевода погоды по её игровому идентификатору
    internal static string GetWeatherKey(string weather)
    {
        return WeatherKeys.GetValueOrDefault(weather, "weather.unknown");
    }
}