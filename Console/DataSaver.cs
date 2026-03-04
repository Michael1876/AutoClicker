using System;
using System.Collections.Generic;
using System.IO;

namespace KeyAuth
{
    public class DataSaver
    {
        private readonly string _outputDir;

        public DataSaver(string outputDir = "results")
        {
            _outputDir = outputDir;
            Directory.CreateDirectory(_outputDir);
        }

        public string SaveFilteredData(List<Dictionary<string, string>> data)
        {
            string filename = Path.Combine(_outputDir, "filtered_dungeon_data_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".txt");

            using (var writer = new StreamWriter(filename, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("Отфильтрованные данные GGE Tracker");
                writer.WriteLine("Время сбора: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine(new string('=', 50) + "\n");

                for (int i = 0; i < data.Count; i++)
                {
                    writer.WriteLine((i + 1) + ". №" + data[i]["number"] + ": " + data[i]["coordinates"]);
                }
            }

            return filename;
        }
    }
}

