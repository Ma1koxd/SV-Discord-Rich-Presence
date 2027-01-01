namespace StardewValleyDiscordRichPresence.Models;

// Инициализируем описание активности и ключ изображения локации.
internal class LocationInfo
{
    // Получаем статус активности для нашего Discord
    public string Status { get; }
    // Получаем ключ к картинке, которая будет в статусе
    public string ImageKey { get; }
    // Получаем информацию (статус+активность) в одном объекте
    public LocationInfo(string status, string imageKey)
    {
        Status = status;
        ImageKey = imageKey;
    }
}