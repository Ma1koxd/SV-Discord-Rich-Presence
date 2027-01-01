using DiscordRPC;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Network;
using StardewValleyDiscordRichPresence.Config;
using StardewValleyDiscordRichPresence.Discord;
using StardewValleyDiscordRichPresence.Formatters;
using StardewValleyDiscordRichPresence.Models;
using StardewValleyDiscordRichPresence.Providers;

namespace StardewValleyDiscordRichPresence;

public class ModEntry : Mod 
{
    private const string ApplicationId = "1586424675817230419";

    private DiscordService? discordService;
    
    private ModConfig config = new();
    
    // SMAPI вызывает Entry один раз при загрузке мода.
    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();
        
        discordService = new(ApplicationId, Monitor); 
        
        Monitor.Log($"Discord Application ID: {ApplicationId}", LogLevel.Info);
        
        LogModInfo(config.ShowDetails);
        
        // Функции, связанные со SMAPI
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        helper.Events.GameLoop.ReturnedToTitle += OnReturnedToTitle;
        helper.Events.Player.Warped += OnWarped;
        helper.Events.GameLoop.TimeChanged += OnTimeChanged;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.Content.LocaleChanged += OnLocaleChanged;
        
        // Функции, связанные с Discord
        discordService.Initialize();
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
        
        string currentWeather = GetWeatherName(weather.Weather);
        string tomorrowWeather = GetWeatherName(weather.WeatherForTomorrow);
        
        Monitor.Log($"Current weather: {currentWeather} ({weather.Weather})\n" +
                    $"Weather tomorrow: {tomorrowWeather} ({weather.WeatherForTomorrow})\n" +
                    $"Raining right now?: {weather.IsRaining}\n" +
                    $"Green rain right now?: {weather.IsGreenRain}", LogLevel.Info);
    }
    
    // Получаем локализованное название погоды
    private string GetWeatherName(string weatherId)
    {
        return Helper.Translation.Get(WeatherStatusProvider.GetWeatherKey(weatherId));
    }
    
    // Устанавливаем статус Discord для главного меню.
    private void UpdateMainMenuPresence()
    {
        string details = Helper.Translation.Get("menu.details");
        string state = Helper.Translation.Get("menu.state");
        string imageText = Helper.Translation.Get("menu.image-text");
        
        discordService?.UpdatePresence(
            details, 
            state, 
            DiscordAssetsFactory.Create("mainmenu", imageText)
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
    
    // Функция, с помощью которой мы объявляем о смене языка игры
    private void OnLocaleChanged(object? sender, LocaleChangedEventArgs e)
    {
        Monitor.Log($"Language changed {e.OldLanguage} -> {e.NewLanguage}", LogLevel.Info);

        UpdateMainMenuPresence();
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
        
        Monitor.Log($"Time changed: {GameDateTimeFormatter.FormatGameTime(oldTime)} -> {GameDateTimeFormatter.FormatGameTime(newTime)}", LogLevel.Info);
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
    
    // Формируем строку с текущей игровой датой и временем
    private string GetGameDateTime(TextMode mode)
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

        return GameDateTimeFormatter.FormatGameDateTime(
            Helper.Translation,
            displayText, 
            currentDayOfMonth, 
            currentYear, 
            currentTime
            );
    }
    
    // Получаем название сезона с заглавной буквы
    private static string GetCurrentSeasonName()
    {
        string currentSeason = Game1.CurrentSeasonDisplayName;
        
        currentSeason = char.ToUpper(currentSeason[0]) + currentSeason[1..];

        return currentSeason;
    }
    
    // Получаем название погоды
    private string GetCurrentWeatherName()
    {
        LocationWeather weather = Game1.currentLocation.GetWeather();
        
        return GetWeatherName(weather.Weather);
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
    
    // Обновляем статус Discord и возвращаем описание локации для логирования
    private string UpdateLocationPresence(GameLocation location, bool logImageKey = false)
    {
        LocationInfo locationInfo = LocationStatusProvider.GetLocationInfo(location.Name);
        
        string locationStatus = Helper.Translation.Get(locationInfo.StatusKey);
        
        Assets locationAssets;

        if (config.TextMode == TextMode.Season && config.ShowSmallImage)
        {
            locationAssets = DiscordAssetsFactory.Create(
                locationInfo.ImageKey,
                location.DisplayName,
                GetWeatherImageKey(location),
                GetCurrentWeatherName()
            );
        }
        else if (config.TextMode == TextMode.Weather && config.ShowSmallImage)
        {
            locationAssets = DiscordAssetsFactory.Create(
                locationInfo.ImageKey, 
                location.DisplayName, 
                Game1.currentSeason, 
                GetCurrentSeasonName()
            );
        }
        else
        {
            locationAssets = DiscordAssetsFactory.Create(
                locationInfo.ImageKey,
                location.DisplayName);
        }
        
        if (logImageKey)
        {
            Monitor.Log($"Small image key: {locationAssets.SmallImageKey ?? "None"}", LogLevel.Info);
        }
        
        discordService?.UpdatePresence(locationStatus, GetGameDateTime(config.TextMode), locationAssets);
        return locationStatus;
    }

    // Освобождаем ресурсы Discord при завершении работы мода
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            discordService?.Dispose();
        }
        
        base.Dispose(disposing);
    }
}