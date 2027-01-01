using DiscordRPC;

namespace StardewValleyDiscordRichPresence.Discord;

internal static class DiscordAssetsFactory
{
    // Создаём объект с изображением и подсказкой для Discord
    internal static Assets Create(string imageKey, string imageText)
    {
        Assets assets = new()
        {
            LargeImageKey = imageKey,
            LargeImageText = imageText
        };
        
        return assets;
    }

    // Создаём объект с большим и маленьким изображением и подсказкой для Discord
    internal static Assets Create(string imageKey, string imageText, string smallImageKey, string smallImageText)
    {
        Assets assets = Create(imageKey, imageText);

        assets.SmallImageKey = smallImageKey;
        assets.SmallImageText = smallImageText;
        
        return assets;
    }
}