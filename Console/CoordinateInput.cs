using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using WindowsInput;
using WindowsInput.Native;

namespace KeyAuth
{
    public class CoordinateInput
    {
        private readonly InputSimulator _sim = new InputSimulator();

        public List<Coordinate> LoadCoordinatesFromFile(string filename)
        {
            var coords = new List<Coordinate>();
            try
            {
                string content = File.ReadAllText(filename);
                var matches = Regex.Matches(content, @"\[(\d+),\s*(\d+)\]");
                foreach (Match match in matches)
                {
                    coords.Add(new Coordinate
                    {
                        First = match.Groups[1].Value,
                        Second = match.Groups[2].Value
                    });
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Ошибка загрузки файла: " + e.Message);
            }
            return coords;
        }

        public void InputSingleCoordinate(string firstNum, string secondNum)
        {
            _sim.Keyboard.KeyPress(VirtualKeyCode.TAB);
            Thread.Sleep(200);
            _sim.Keyboard.TextEntry(firstNum);
            Thread.Sleep(200);
            _sim.Keyboard.KeyPress(VirtualKeyCode.TAB);
            Thread.Sleep(200);
            _sim.Keyboard.TextEntry(secondNum);
            Thread.Sleep(200);
            _sim.Keyboard.KeyPress(VirtualKeyCode.RETURN);
            Thread.Sleep(500);
            Console.WriteLine("✓ Введены координаты: " + firstNum + ", " + secondNum);
        }
    }
}

