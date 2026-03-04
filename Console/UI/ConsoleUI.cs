using System;
using System.Collections.Generic;
using System.Linq;

namespace KeyAuth.UI
{
    public class ConsoleUI
    {
        public void ShowWelcomeScreen()
        {
            Console.Clear();
            Console.Title = "GGE Tracker Bot";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("               GGE BOT v1.0");
            Console.WriteLine("==================================================");
            Console.ResetColor();
        }

        public void ShowInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[*] {message}");
            Console.ResetColor();
        }

        public void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[+] {message}");
            Console.ResetColor();
        }

        public void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[-] ОШИБКА: {message}");
            Console.ResetColor();
        }

        public void WaitForKey()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey(true);
        }

        public string PromptForLicense()
        {
            Console.Write("\nПожалуйста, введите ваш ключ доступа: ");
            return ReadPassword();
        }

        public MainMenuChoice ShowMainMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("          ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("==================================================");
            Console.ResetColor();

            Console.WriteLine("1. Парсинг данных с GGE Tracker");
            Console.WriteLine("2. Запуск автоматизации");
            Console.WriteLine("3. Выход");
            Console.Write("\nВыберите опцию: ");

            string choice = Console.ReadLine()?.Trim();

            if (Enum.TryParse(choice, out MainMenuChoice result) && Enum.IsDefined(typeof(MainMenuChoice), result))
            {
                return result;
            }

            return MainMenuChoice.Invalid;
        }

        public ScriptConfig ShowAutomationMenu(Scripts scripts)
        {
            Console.WriteLine("\n1. Сценарии С КООРДИНАТАМИ");
            Console.WriteLine("2. Сценарии БЕЗ КООРДИНАТ");
            Console.Write("Выберите тип: ");

            string type = Console.ReadLine()?.Trim();

            Dictionary<string, ScriptConfig> selectedScripts = type == "1"
                ? scripts.WithCoordinates
                : scripts.WithoutCoordinates;

            var keys = selectedScripts.Keys.ToList();

            Console.WriteLine("\nДоступные сценарии:");
            for (int i = 0; i < keys.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {selectedScripts[keys[i]].Name}");
            }

            Console.Write("\nВыберите сценарий: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= keys.Count)
            {
                return selectedScripts[keys[idx - 1]];
            }

            return null;
        }

        // Безопасный ввод пароля (замена на звездочки)
        private string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo info = Console.ReadKey(true);

            while (info.Key != ConsoleKey.Enter)
            {
                if (info.Key != ConsoleKey.Backspace)
                {
                    Console.Write("*");
                    password += info.KeyChar;
                }
                else if (info.Key == ConsoleKey.Backspace)
                {
                    if (!string.IsNullOrEmpty(password))
                    {
                        password = password.Substring(0, password.Length - 1);
                        int pos = Console.CursorLeft;
                        Console.SetCursorPosition(pos - 1, Console.CursorTop);
                        Console.Write(" ");
                        Console.SetCursorPosition(pos - 1, Console.CursorTop);
                    }
                }
                info = Console.ReadKey(true);
            }

            Console.WriteLine();
            return password.Trim();
        }
    }
}