using DiscordRPC;
using DiscordRPC.Message;
using StardewModdingAPI;

namespace StardewValleyDiscordRichPresence.Discord;

internal class DiscordService : IDisposable
{
    private readonly DiscordRpcClient client;
    private readonly IMonitor monitor;
    
    // Создаём клиент Discord с переданным идентификатором нашего приложения
    internal DiscordService(string applicationId, IMonitor monitor)
    {
        client = new(applicationId);
        this.monitor = monitor;
    }

    // Настраиваем и запускаем подключение к Discord
    internal void Initialize()
    {
        client.OnReady += OnDiscordReady;
        
        client.SkipIdenticalPresence = false;
        client.Initialize();
    }
    
    // Функция, с помощью которой мы объявляем о подключении к Discord
    private void OnDiscordReady(object? sender, ReadyMessage e)
    {
        monitor.Log("Successfully connected to Discord!", LogLevel.Info);
    }
    
    // Формируем и отправляем обновлённый статус в Discord
    internal void UpdatePresence(string details, string state, Assets assets)
    {
        RichPresence presence = new()
        {
            Details = details,
            State = state,
            Assets = assets
        };
        
        client.SetPresence(presence);
    }

    // Отписываемся от событий и освобождаем ресурсы клиента Discord.
    public void Dispose()
    {
        client.OnReady -= OnDiscordReady;
        client.Dispose();
    }
}