using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace KeyAuth
{
    public class Automation
    {
        private readonly ClickEngine _clickEngine;
        private readonly CoordinateInput _coordinateInput;
        private volatile bool _isRunning;

        public Automation(ClickEngine clickEngine, CoordinateInput coordinateInput)
        {
            _clickEngine = clickEngine;
            _coordinateInput = coordinateInput;
        }

        public void RunScriptWithCoords(ScriptConfig scriptData)
        {
            var coordsList = new List<Coordinate>();

            if (scriptData.Source == "parsing")
            {
                var dir = new DirectoryInfo("results");
                if (dir.Exists)
                {
                    var latestFile = dir.GetFiles("filtered_dungeon_data_*.txt")
                                        .OrderByDescending(f => f.CreationTime)
                                        .FirstOrDefault();
                    if (latestFile != null)
                    {
                        coordsList = _coordinateInput.LoadCoordinatesFromFile(latestFile.FullName);
                    }
                }
            }
            else
            {
                coordsList = scriptData.Coordinates;
            }

            if (coordsList.Count == 0)
            {
                Console.WriteLine("❌ Нет координат для выполнения скрипта!");
                return;
            }

            Console.WriteLine("\nЗапуск скрипта '" + scriptData.Name + "' для " + coordsList.Count + " наборов...");
            Console.WriteLine("Нажмите Enter чтобы начать...");
            Console.ReadLine();

            int successful = 0;
            for (int i = 0; i < coordsList.Count; i++)
            {
                Console.WriteLine("\n=== Обработка " + (i + 1) + "/" + coordsList.Count + ": " + coordsList[i].First + ", " + coordsList[i].Second + " ===");
                Thread.Sleep(2000);

                bool daWasClicked = false;
                bool success = true;

                foreach (var action in scriptData.Sequence)
                {
                    if (action == "INPUT_COORDINATES")
                    {
                        _coordinateInput.InputSingleCoordinate(coordsList[i].First, coordsList[i].Second);
                    }
                    else if (action == "CHECK_DA")
                    {
                        if (_clickEngine.ClickImage("Да")) daWasClicked = true;
                        if (_clickEngine.ClickImage("Да")) daWasClicked = true;
                        if (!daWasClicked)
                        {
                            Console.WriteLine("  ❌ Кнопка 'Да' не найдена. Пропуск.");
                            success = false;
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("  Действие: " + action);
                        _clickEngine.ClickImage(action);
                    }
                    Thread.Sleep(100);
                }

                if (success) successful++;
            }
            Console.WriteLine("\n=== РЕЗУЛЬТАТ ===\nУспешно: " + successful + " из " + coordsList.Count);
        }

        public void RunScriptWithoutCoords(ScriptConfig scriptData)
        {
            _isRunning = true;
            Console.WriteLine("\nЗапуск скрипта: " + scriptData.Name);
            Console.WriteLine("Нажмите любую клавишу для остановки...");

            Thread workerThread = new Thread(() =>
            {
                while (_isRunning)
                {
                    foreach (var action in scriptData.Sequence)
                    {
                        if (!_isRunning) break;
                        Console.WriteLine("  Действие: " + action);
                        _clickEngine.ClickImage(action);
                        Thread.Sleep(100);
                    }
                    Console.WriteLine("Цикл завершен, ожидание...");
                    Thread.Sleep(1000);
                }
            });

            workerThread.Start();
            Console.ReadKey(true);

            _isRunning = false;
            workerThread.Join();
            Console.WriteLine("\nСкрипт остановлен пользователем.");
        }
    }
}

