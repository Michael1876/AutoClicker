using System;
using System.IO;
using System.Text.Json;

namespace KeyAuth
{
    public class ScriptManager
    {
        private readonly string _filepath;
        public AppSettings Data { get; private set; }

        private const string DefaultJson = @"{
            ""scripts"": {
                ""with_coordinates"": {
                    ""parsing_1"": { ""name"": ""Атака по целям из  (GGE Tracker)"", ""source"": ""parsing"", ""sequence"": [ ""INPUT_COORDINATES"", ""Подбор"", ""Атака"", ""CHECK_DA"", ""ВыбранныеВолны"", ""Нападение"", ""Перья"", ""ДаК"" ] },
                    ""manual_1"": { ""name"": ""Ручная атака (Тип 1 - Стандарт)"", ""source"": ""manual"", ""coordinates"": [], ""sequence"": [ ""INPUT_COORDИНАТЫ"", ""Подбор"", ""Атака"", ""CHECK_DA"", ""Нападение"" ] },
                    ""manual_2"": { ""name"": ""Ручная атака (Тип 2 - Быстрая)"", ""source"": ""manual"", ""coordinates"": [], ""sequence"": [ ""INPUT_COORDИНАТЫ"", ""Атака"", ""Да"" ] }
                },
                ""without_coordinates"": {
                    ""no_coord_1"": { ""name"": ""Сбор ресурсов (Авто)"", ""sequence"": [ ""Подбор"", ""Атака"", ""CHECK_DA"", ""ВыбранныеВолны"", ""Нападение"", ""Перья"", ""ДаК"" ] }
                    ""no_coord_2"": { ""name"": ""Сбор ресурсов (Авто)"", ""sequence"": [ ""Подбор"", ""Атака"", ""CHECK_DA"", ""ВыбранныеВолны"", ""Нападение"", ""Золото"", ""ДаК"" ] }
                    ""no_coord_3"": { ""name"": ""Сбор ресурсов (Авто)"", ""sequence"": [ ""Подбор"", ""Атака"", ""CHECK_DA"", ""ВыбранныеВолны"", ""Нападение"", ""Перья"", ""ДаК"" ] }
                }
            },
            ""license_key"": """"
        }";

        public ScriptManager(string filepath = "scripts.json")
        {
            _filepath = filepath;
            LoadData();
        }

        private void LoadData()
        {
            if (!File.Exists(_filepath))
            {
                Console.WriteLine("Файл " + _filepath + " не найден. Создаю базовый конфиг...");
                File.WriteAllText(_filepath, DefaultJson);
            }

            try
            {
                string json = File.ReadAllText(_filepath);
                Data = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка чтения JSON: " + ex.Message + ". Использую базовый конфиг.");
                Data = JsonSerializer.Deserialize<AppSettings>(DefaultJson);
            }
        }

        public void SaveData()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Data, options);
            File.WriteAllText(_filepath, json);
        }
    }
}

