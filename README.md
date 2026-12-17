<<<<<<< HEAD
# AzureYachts — запуск в Visual Studio Code

Проект: ASP.NET Core MVC на .NET 10, с Entity Framework Core и локальной базой SQLite (`azureyachts.db`). Код приложения сохранён; добавлены настройки VS Code для сборки и запуска.

## Один раз подготовить компьютер

1. Установить .NET 10 SDK.
2. Установить Visual Studio Code.
3. В VS Code установить рекомендуемые расширения **C# Dev Kit** и **C#** (Extensions предложит их автоматически при первом открытии проекта).

## Запуск

1. В VS Code выбрать **File → Open Folder…** и открыть папку `AzureYachts-VSCode`.
2. Дождаться установки NuGet-пакетов при первом запуске.
3. Нажать **F5** и выбрать конфигурацию **AzureYachts (HTTPS)**. Страница откроется в браузере.

Также можно запустить без отладчика: Terminal → New Terminal, затем `dotnet watch --project AzureYachts.csproj run --launch-profile https`.

Если браузер впервые выдаёт предупреждение о локальном HTTPS-сертификате, выполните `dotnet dev-certs https --trust` в терминале и перезапустите приложение.

## Developer Tunnel

Tunnel создаётся отдельно от настроек проекта. После запуска приложения откройте второй терминал VS Code:

1. Войдите в Dev Tunnels CLI командой `devtunnel user login` (если вход ещё не выполнен).
2. Запустите `devtunnel host -p 5179 --protocol http`.
3. Откройте выданный URL. По умолчанию туннель требует входа; не добавляйте `--allow-anonymous`, если не хотите открыть сайт любому человеку в интернете.

Остановить приложение и туннель можно через `Ctrl+C` в соответствующих терминалах.
=======
# Yahtochki
>>>>>>> bba7691c33f982c4b14671039d5d8da337f938fa
