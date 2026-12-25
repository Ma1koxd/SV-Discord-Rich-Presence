using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod
{
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        LogModInfo(false);
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.ReturnedToTitle += OnReturnedToTitle;
        helper.Events.Player.Warped += OnWarped;
    }
    
    // Получаем сообщения для обозначения локаций
    private string GetLocationStatus(string locationName)
    {
        switch (locationName)
        {
            case "FarmHouse":
                return "Отдыхает дома.";
            case "Farm":
                return "Занимается фермой.";
            case "BusStop":
                return "На автобусной остановке.";
            case "Town":
                return "Гуляет по городу.";
            default:
                return "Исследует долину.";
        }
    }
    
    // Получаем всю информацию об игроке в сохранении
    private void LogPlayerInfo()
    {
        string playerName = Game1.player.Name;
        GameLocation location = Game1.currentLocation;
        int playerMoney = Game1.player.Money;
        
        Monitor.Log($"Player Name: {playerName}\n" +
                    $"Current Location: {location.DisplayName}\n" +
                    $"Player's money: {playerMoney}", LogLevel.Info);
    }

    // Выводим все данные о моде в консоль.
    private void LogModInfo(bool showDetails)
    {
        // Получаем данные из манифеста, чтобы не дублировать их в коде.
        string modName = ModManifest.Name;
        string modVersion = ModManifest.Version.ToString();
        string modAuthor = ModManifest.Author;

        if (showDetails) 
        {
            Monitor.Log($"Mod: {modName}", LogLevel.Info);
            Monitor.Log($"Version: {modVersion}", LogLevel.Info);
            Monitor.Log($"Author: {modAuthor}", LogLevel.Info);
        } 
        else
        {
            string summary = GetModSummary(modName, modVersion, modAuthor);
            Monitor.Log(summary, LogLevel.Info);
        }
    }

    // Формируем строку со всей общей информацией
    private string GetModSummary(string name, string version, string author)
    {
        return $"{name} v{version} by {author}";
    }
    
    // Функция, с помощью который мы объявляем о запуске игры
    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        Monitor.Log("Game launched!", LogLevel.Info);
    }
    
    // Функция, с помощью который мы объявляем о загрузке сохранения
    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        Monitor.Log("Save loaded!", LogLevel.Info);
        
        LogPlayerInfo();
    }
    
    // Функция, с помощью который мы объявляем о возвращении в главное меню
    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        Monitor.Log("Returned to main menu!", LogLevel.Info);
    }

    // Функция, с помощью которой мы объявляем о смене локации
    private void OnWarped(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer)
        {
            return;
        }
        
        string playerName = e.Player.Name;
        GameLocation oldLocation = e.OldLocation;
        GameLocation newLocation = e.NewLocation;

        string locationStatus = GetLocationStatus(newLocation.Name);
        
        /*
        // 1-ый вариант как выводить информацию о локации
        Monitor.Log($"Player Name: {playerName}\n" +
                    $"Old location: {oldLocation.Name}\n" +
                    $"New location: {newLocation.Name}", LogLevel.Info); 
        */
        
        // 2-ой вариант как выводить информацию о локации
        Monitor.Log($"{playerName} moved from {oldLocation.Name} to {newLocation.Name}.", LogLevel.Info);
        Monitor.Log($"Status: {locationStatus}", LogLevel.Info);
    }
    
}