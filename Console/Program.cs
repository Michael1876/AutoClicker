using System;
using System.Threading;
using KeyAuth.UI;
using GGE.Security; 

namespace KeyAuth
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Инициализация базовых компонентов
            var consoleUI = new ConsoleUI();

            // SecurityFacade берется из библиотеки GGETracker.Security
            var securityFacade = new SecurityFacade();
            var scriptManager = new ScriptManager();

            consoleUI.ShowWelcomeScreen();
            consoleUI.ShowInfo("Подключение к серверу авторизации...");



            // 2. Инициализация защиты
            if (!securityFacade.Initialize(out string initError))
            {
                consoleUI.ShowError($"Ошибка инициализации: {initError}");
                Thread.Sleep(3000);
                Environment.Exit(0);
            }

            // 3. Процесс Авторизации
            string savedKey = scriptManager.Data.LicenseKey;
            AuthToken validToken = null; 

            if (!string.IsNullOrWhiteSpace(savedKey))
            {
                consoleUI.ShowInfo("Проверка сохраненного ключа...");
                validToken = securityFacade.TryAuthenticate(savedKey, out string authError);

                if (validToken == null)
                {
                    consoleUI.ShowError($"Сохраненный ключ недействителен: {authError}");
                }
            }

            // Цикл ввода ключа, пока не получат валидный токен
            while (validToken == null)
            {
                string newKey = consoleUI.PromptForLicense();
                validToken = securityFacade.TryAuthenticate(newKey, out string authError);

                if (validToken != null)
                {
                    scriptManager.Data.LicenseKey = newKey;
                    scriptManager.SaveData();
                }
                else
                {
                    consoleUI.ShowError(authError);
                }
            }

            consoleUI.ShowSuccess($"Доступ разрешен");
            Thread.Sleep(2000);

            // 4. Запуск фоновой защиты из библиотеки GGE
            //securityFacade.StartBackgroundMonitoring();

            // 5. Отложенная инициализация тяжелых компонентов
            consoleUI.ShowInfo("Загрузка компонентов (Selenium, ClickEngine)...");
            var parser = new Parser();
            var saver = new DataSaver();
            var clickEngine = new ClickEngine();
            var coordinateInput = new CoordinateInput();
            var automation = new Automation(clickEngine, coordinateInput);

            // 6. Главный цикл приложения
            RunMainLoop(consoleUI, scriptManager, parser, saver, automation);
        }

        static void RunMainLoop(ConsoleUI ui, ScriptManager scriptManager, Parser parser, DataSaver saver, Automation automation)
        {
            while (true)
            {
                MainMenuChoice choice = ui.ShowMainMenu();

                switch (choice)
                {
                    case MainMenuChoice.ParseData:
                        ui.ShowInfo("Запуск парсера...");
                        var result = parser.ScrapeData();
                        var filtered = result.filtered;

                        if (filtered.Count > 0)
                        {
                            string savedPath = saver.SaveFilteredData(filtered);
                            ui.ShowSuccess($"Успешно! Сохранено в: {savedPath}");
                        }
                        else
                        {
                            ui.ShowInfo("Парсинг завершен, но подходящих данных не найдено.");
                        }
                        ui.WaitForKey();
                        break;

                    case MainMenuChoice.RunAutomation:
                        var selectedScript = ui.ShowAutomationMenu(scriptManager.Data.Scripts);

                        if (selectedScript != null)
                        {
                            if (selectedScript.Source == "parsing" || selectedScript.Coordinates.Count > 0)
                            {
                                automation.RunScriptWithCoords(selectedScript);
                            }
                            else
                            {
                                automation.RunScriptWithoutCoords(selectedScript);
                            }
                        }
                        else
                        {
                            ui.ShowError("Отмена. Неверный выбор сценария.");
                        }
                        ui.WaitForKey();
                        break;

                    case MainMenuChoice.Exit:
                        ui.ShowInfo("Завершение работы GGE Tracker Bot...");
                        Thread.Sleep(1000);
                        Environment.Exit(0);
                        break;

                    case MainMenuChoice.Invalid:
                    default:
                        ui.ShowError("Неверная опция. Пожалуйста, выберите пункт из меню.");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }
    }
}