namespace StardewValleyDiscordRichPresence.Models;

// Инициализируем ключ перевода описания активности и ключ изображения локации.
internal class LocationInfo
{
    // Получаем ключ перевода статуса активности для нашего Discord
    public string StatusKey { get; }
    // Получаем ключ к картинке, которая будет в статусе
    public string ImageKey { get; }
    // Получаем ключ перевода статуса для локации
    public LocationInfo(string statusKey, string imageKey)
    {
        StatusKey = statusKey;
        ImageKey = imageKey;
    }
}