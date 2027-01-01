<h1 align="center">Stardew Valley Discord Rich Presence</h1>

<p align="center">
  <img src="images/locations.png" alt="Дом, ферма, автобусная остановка, город, пляж и долина">
</p>

<p align="center">
  <a href="../README.md">English</a> · <strong>Русский</strong>
</p>

Мод для [SMAPI](https://smapi.io/) показывает в профиле Discord текущую локацию фермера, дату и время в игре. Статус обновляется вместе с игровыми часами и при смене локации. Рядом с датой можно показать сезон или погоду.

<p align="center">
  <img src="images/discord-menu-ru.png" width="48%" alt="В главном меню. Выбирает сохранение.">
  <img src="images/discord-farmhouse-ru.png" width="48%" alt="Отдыхает дома. Весна, 16 число, год 1, 06:20. Значок дождя.">
</p>

<p align="center">
  <img src="images/discord-farm-ru.png" width="48%" alt="Занимается фермой. Весна, 16 число, год 1, 11:00. Значок дождя.">
  <img src="images/discord-beach-ru.png" width="48%" alt="Отдыхает на пляже. Дождь, 16 число, год 1, 06:00. Значок весны.">
</p>

У дома фермера, фермы, автобусной остановки, города Пеликан и пляжа свои картинки и подписи. В других локациях друзья увидят пейзаж с подписью «Исследует долину». После выхода из сохранения в профиле снова появится «В главном меню».

**Язык статуса зависит от языка игры.** Мод поддерживает русский и английский. Если вы выбрали другой язык, SMAPI покажет подписи мода на английском. Названия сезонов и локаций мод берёт из игры.

## Установка

Мод проверен на Windows 11 со Stardew Valley 1.6.15 и SMAPI 4.5.2. В [манифесте](../StardewValleyDiscordRichPresence/manifest.json) указана минимальная версия SMAPI 4.0.0.

1. Установите [SMAPI](https://smapi.io/) и запустите [приложение Discord для компьютера](https://discord.com/download).
2. Скачайте ZIP-архив мода со [страницы релизов](https://github.com/Ma1koxd/SV-Discord-Rich-Presence/releases). Если готового архива пока нет, [соберите мод из исходников](#сборка-из-исходников). В архиве GitHub `Source code (zip)` нет готовых DLL.
3. Распакуйте архив в папку `Mods` в каталоге игры. Проверьте расположение файлов.

   ```text
   Mods/
   └── StardewValleyDiscordRichPresence/
       ├── manifest.json
       ├── StardewValleyDiscordRichPresence.dll
       ├── DiscordRPC.dll
       └── i18n/
           ├── default.json
           └── ru.json
   ```

4. Запустите Stardew Valley через SMAPI. Когда мод подключится к Discord, в консоли появится `Successfully connected to Discord!`. Загрузите сохранение и откройте свой профиль в Discord.

## Настройки

После первого запуска закройте игру и откройте `Mods/StardewValleyDiscordRichPresence/config.json`. Сохраните изменения и запустите игру снова.

`TextMode` определяет, что появится рядом с датой.

- `"Season"` (по умолчанию) показывает сезон. На снимке с фермой в статусе написано «Весна», а зонт обозначает дождь.
- `"Weather"` показывает погоду. На снимке с пляжем в статусе написано «Дождь», а розовый цветок обозначает весну.

Чтобы скрыть значок, укажите `"ShowSmallImage": false`.

| `TextMode` | `ShowSmallImage` | Строка в Discord | Значок |
| --- | --- | --- | --- |
| `"Season"` | `true` | Весна, 16 число \| Год 1 \| 06:00 | Синий зонт |
| `"Weather"` | `true` | Дождь, 16 число \| Год 1 \| 06:00 | Розовый цветок |
| `"Season"` | `false` | Весна, 16 число \| Год 1 \| 06:00 | Скрыт |
| `"Weather"` | `false` | Дождь, 16 число \| Год 1 \| 06:00 | Скрыт |

В режиме `"Season"` во время зелёного дождя вместо синего зонта появится зелёный.

### Настройки по умолчанию

```json
{
  "ShowDetails": false,
  "LogLocationChanges": false,
  "LogTimeChanges": false,
  "TextMode": "Season",
  "ShowSmallImage": true
}
```

Первые три настройки управляют выводом в консоль SMAPI. Если отключить их все, статус в Discord по-прежнему будет обновляться.

- `ShowDetails` выводит название, версию и автора мода на отдельных строках при запуске.
- `LogLocationChanges` при смене локации выводит имя вашего персонажа, названия прежней и новой локаций и новый статус в Discord.
- `LogTimeChanges` выводит предыдущее и текущее время при каждом изменении игровых часов.

## Если статус или значок не виден

- Запустите приложение Discord на том же компьютере, что и игру. Через браузер мод подключиться не сможет.
- Если мод подключился, но друзья не видят статус, проверьте [настройки видимости активности в Discord](https://support.discord.com/hc/ru/articles/7931156448919-ЧаВо-по-обмену-активностями-в-Discord).
- Загрузите сохранение и найдите `Small image key` в файле `SMAPI-latest.txt`. Если видите `None`, проверьте, включён ли значок в `config.json` (`"ShowSmallImage": true`).

## Сборка из исходников

Для сборки нужны установленная игра, SMAPI и .NET SDK с поддержкой `net6.0`. Выполните команду в корне репозитория.

```sh
dotnet build StardewValleyDiscordRichPresence.sln -c Release -p:EnableModDeploy=false
```
