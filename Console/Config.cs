using System.Collections.Generic;

namespace KeyAuth
{
    public static class Config
    {
        public static readonly Dictionary<string, string> ImagePaths = new Dictionary<string, string>
        {
            { "Атака", "images/1.png" },
            { "Да", "images/2.png" },
            { "ВыбранныеВолны", "images/3.png" },
            { "Подбор", "images/4.png" },
            { "Нападение", "images/5.png" },
            { "Перья", "images/6.png" },
            { "ДаК", "images/7.png" },
            { "ПерейтикКЦели", "images/0.png" }
        };

        public const double Confidence = 0.8;
        public const int ClickDelayMs = 500;
        public const int RetryCount = 1;
        public const int RetryDelayMs = 300;
        public const int MinSpecialInterval = 6;
        public static readonly int[] SearchRegion = { 0, 0, 1920, 1080 };
        public static readonly double[] Scales = { 0.9, 1.0, 1.1 };
    }
}

