using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KeyAuth
{
    public class AppSettings
    {
        [JsonPropertyName("scripts")]
        public Scripts Scripts { get; set; } = new Scripts();

        [JsonPropertyName("license_key")]
        public string LicenseKey { get; set; } = "";
    }

    public class Scripts
    {
        [JsonPropertyName("with_coordinates")]
        public Dictionary<string, ScriptConfig> WithCoordinates { get; set; } = new Dictionary<string, ScriptConfig>();

        [JsonPropertyName("without_coordinates")]
        public Dictionary<string, ScriptConfig> WithoutCoordinates { get; set; } = new Dictionary<string, ScriptConfig>();
    }

    public class ScriptConfig
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("source")]
        public string Source { get; set; } = "";

        [JsonPropertyName("coordinates")]
        public List<Coordinate> Coordinates { get; set; } = new List<Coordinate>();

        [JsonPropertyName("sequence")]
        public List<string> Sequence { get; set; } = new List<string>();
    }

    public class Coordinate
    {
        [JsonPropertyName("first")]
        public string First { get; set; } = "";

        [JsonPropertyName("second")]
        public string Second { get; set; } = "";
    }
}

