using DiscordRPC;
using DiscordRPC.Message;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Network;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod 
{
    private readonly DiscordRpcClient discordClient = new("1586424675817230419");
    
    private ModConfig config = new();
    
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();
        
        Monitor.Log($"Discord Application ID: {discordClient.ApplicationID}", LogLevel.Info);
        
        LogModInfo(config.ShowDetails);
        
        // Функции, связанные со SMAPI
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.ReturnedToTitle += OnReturnedToTitle;
        helper.Events.Player.Warped += OnWarped;
        helper.Events.GameLoop.TimeChanged += OnTimeChanged;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        
        // Функции, связанные с Discord
        discordClient.OnReady += OnDiscordReady;
        //      Разрешаем повторную отправку статуса при переподключении Discord.
        discordClient.SkipIdenticalPresence = false;
        discordClient.Initialize();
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

    // Получаем всю информацию о погоде
    private void LogWeather(GameLocation location)
    {
        LocationWeather weather = location.GetWeather();
        
        string currentWeather = WeatherStatusProvider.GetWeatherName(weather.Weather);
        string tomorrowWeather = WeatherStatusProvider.GetWeatherName(weather.WeatherForTomorrow);
        
        Monitor.Log($"Current weather: {currentWeather} ({weather.Weather})\n" +
                    $"Weather tomorrow: {tomorrowWeather} ({weather.WeatherForTomorrow})\n" +
                    $"Raining right now?: {weather.IsRaining}\n" +
                    $"Green rain right now?: {weather.IsGreenRain}", LogLevel.Info);
    }
    
    // Устанавливаем статус Discord для главного меню.
    private void UpdateMainMenuPresence()
    {
        UpdateDiscordPresence(
            "В главном меню", 
            "Выбирает сохранение", 
            CreateAssets("mainmenu", "Главное меню")
            );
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
    private static string GetModSummary(string name, string version, string author)
    {
        return $"{name} v{version} by {author}";
    }
    
    // Функция, с помощью который мы объявляем о запуске игры
    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        Monitor.Log("Game launched!", LogLevel.Info);

        UpdateMainMenuPresence();
    }
    
    // Функция, с помощью который мы объявляем о загрузке сохранения
    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        Monitor.Log("Save loaded!", LogLevel.Info);
        
        LogPlayerInfo();
        
        UpdateLocationPresence(Game1.currentLocation, logImageKey: true);
    }
    
    // Функция, с помощью который мы объявляем об изменении времени в игре
    private void OnTimeChanged(object? sender, TimeChangedEventArgs e)
    {
        UpdateLocationPresence(Game1.currentLocation);
        
        if (!config.LogTimeChanges)
        {
            return;
        }
        
        int oldTime = e.OldTime;
        int newTime = e.NewTime;
        
        Monitor.Log($"Time changed: {FormatGameTime(oldTime)} -> {FormatGameTime(newTime)}", LogLevel.Info);
    }
    
    // Функция, с помощью который мы объявляем о возвращении в главное меню
    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        Monitor.Log("Returned to main menu!", LogLevel.Info);

        UpdateMainMenuPresence();
    }

    // Функция, с помощью которой мы объявляем о смене локации
    private void OnWarped(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer)
        {
            return;
        }
        
        GameLocation newLocation = e.NewLocation;

        string locationStatus = UpdateLocationPresence(newLocation);
        
        if (!config.LogLocationChanges)
        {
            return;
        }
        
        string playerName = e.Player.Name;
        GameLocation oldLocation = e.OldLocation;
        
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
    
    // Функция, с помощью которой мы объявляем о начале нового дня
    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        Monitor.Log("New Day Started!", LogLevel.Info);
        
        LogGameDate();
        LogWeather(Game1.currentLocation);
    }

    // Получаем в отформатированном формате (чч:мм) время игры
    private static string FormatGameTime(int timeOfDay)
    {
        int hours = (timeOfDay / 100) % 24;
        int minutes = timeOfDay % 100;

        return $"{hours:d2}:{minutes:d2}";
    }
    
    // Формируем строку с текущей игровой датой и временем
    private static string GetGameDateTime(TextMode mode)
    {
        string displayText = mode switch
        {
            TextMode.Season => GetCurrentSeasonName(),
            TextMode.Weather => GetCurrentWeatherName(),
            _ => GetCurrentSeasonName(),
        };
        
        int currentDayOfMonth = Game1.dayOfMonth;
        int currentYear = Game1.year;

        int currentTime = Game1.timeOfDay;

        return $"{displayText}, {currentDayOfMonth} число " +
               $"| Год {currentYear} | {FormatGameTime(currentTime)}";
    }
    
    // Получаем название сезона с заглавной буквы
    private static string GetCurrentSeasonName()
    {
        string currentSeason = Game1.CurrentSeasonDisplayName;
        
        currentSeason = char.ToUpper(currentSeason[0]) + currentSeason[1..];

        return currentSeason;
    }
    
    // Получаем название погоды
    private static string GetCurrentWeatherName()
    {
        LocationWeather weather = Game1.currentLocation.GetWeather();
        string currentWeather = WeatherStatusProvider.GetWeatherName(weather.Weather);
        
        return currentWeather;
    }
    
    // Получаем название-ключ для маленькой картинки в Discord
    private static string GetWeatherImageKey(GameLocation location)
    {
        return location.GetWeather().Weather.ToLowerInvariant();
    }
    
    // Выводим информацию о времени в сохранении
    private void LogGameDate()
    {
        Monitor.Log($"Current date: {GetGameDateTime(config.TextMode)}", LogLevel.Info);
    }
    
    // Функция, с помощью которой мы объявляем о подключении к Discord
    private void OnDiscordReady(object? sender, ReadyMessage e)
    {
        Monitor.Log("Successfully connected to Discord!", LogLevel.Info);
    }
    
    // Формируем и отправляем обновлённый статус в Discord
    private void UpdateDiscordPresence(string details, string state, Assets assets)
    {
        RichPresence presence = new()
        {
            Details = details,
            State = state,
            Assets = assets
        };
        
        discordClient.SetPresence(presence);
    }
    
    // Обновляем статус Discord и возвращаем описание локации для логирования
    private string UpdateLocationPresence(GameLocation location, bool logImageKey = false)
    {
        LocationInfo locationInfo = LocationStatusProvider.GetLocationInfo(location.Name);
        
        Assets locationAssets = CreateAssets(locationInfo.ImageKey, location.DisplayName);
        
        if (config.ShowSmallImage)
        {
            if (config.TextMode == TextMode.Season)
            {
                locationAssets.SmallImageKey = GetWeatherImageKey(location);
                locationAssets.SmallImageText = GetCurrentWeatherName();
            }
            else if (config.TextMode == TextMode.Weather)
            {
                locationAssets.SmallImageKey = Game1.currentSeason;
                locationAssets.SmallImageText = GetCurrentSeasonName();
            }
        }
        
        if (logImageKey)
        {
            Monitor.Log($"Small image key: {locationAssets.SmallImageKey ?? "None"}", LogLevel.Info);
        }
        
        UpdateDiscordPresence(locationInfo.Status, GetGameDateTime(config.TextMode), locationAssets);
        return locationInfo.Status;
    }
    
    // Создаём объект с изображением и подсказкой для Discord
    private static Assets CreateAssets(string imageKey, string imageText)
    {
        Assets assets = new()
        {
            LargeImageKey = imageKey,
            LargeImageText = imageText
        };
        
        return assets;
    }
}