using System;
using System.Drawing;
using System.IO;
using System.Threading;
using OpenCvSharp;
using OpenCvSharp.Extensions;
// Обратите внимание: класс Point может конфликтовать между System.Drawing и OpenCvSharp.
// Здесь подразумевается System.Drawing.Point в качестве возвращаемого значения.

namespace KeyAuth
{
    public class ImageFinder
    {
        public static System.Drawing.Point? FindImage(string imageKey)
        {
            if (!Config.ImagePaths.TryGetValue(imageKey, out string templatePath) || !File.Exists(templatePath))
            {
                Console.WriteLine("[!] Изображение для '" + imageKey + "' не найдено по пути: " + templatePath);
                return null;
            }

            // ОПТИМИЗАЦИЯ: Читаем шаблон с диска ОДИН раз до начала цикла поиска
            using (var template = Cv2.ImRead(templatePath))
            {
                for (int attempt = 1; attempt <= Config.RetryCount; attempt++)
                {
                    try
                    {
                        using (var screenBmp = new Bitmap(Config.SearchRegion[2], Config.SearchRegion[3]))
                        {
                            using (var g = Graphics.FromImage(screenBmp))
                            {
                                g.CopyFromScreen(Config.SearchRegion[0], Config.SearchRegion[1], 0, 0, screenBmp.Size);
                            }

                            using (var screenBgra = BitmapConverter.ToMat(screenBmp))
                            using (var screen = new Mat()) // Создаем пустой Mat для конвертации
                            {
                                // КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Удаляем альфа-канал из скриншота экрана.
                                // Теперь оба изображения (и screen, и template) будут 3-канальными (BGR).
                                Cv2.CvtColor(screenBgra, screen, ColorConversionCodes.BGRA2BGR);

                                foreach (var scale in Config.Scales)
                                {
                                    using (var resizedTemplate = new Mat())
                                    {
                                        Cv2.Resize(template, resizedTemplate, new OpenCvSharp.Size(), scale, scale);

                                        using (var res = new Mat())
                                        {
                                            Cv2.MatchTemplate(screen, resizedTemplate, res, TemplateMatchModes.CCoeffNormed);

                                            Cv2.MinMaxLoc(res, out double minVal, out double maxVal, out OpenCvSharp.Point minLoc, out OpenCvSharp.Point maxLoc);

                                            if (maxVal >= Config.Confidence)
                                            {
                                                return new System.Drawing.Point(
                                                    maxLoc.X + resizedTemplate.Width / 2 + Config.SearchRegion[0],
                                                    maxLoc.Y + resizedTemplate.Height / 2 + Config.SearchRegion[1]
                                                );
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        Thread.Sleep(Config.RetryDelayMs);
                    }
                    catch (Exception ex) // ВАЖНО: ловим конкретную ошибку
                    {
                        // Теперь, если OpenCV упадет, вы увидите почему, а не просто получите null
                        Console.WriteLine($"[!] Ошибка при поиске (попытка {attempt}): {ex.Message}");
                        Thread.Sleep(Config.RetryDelayMs);
                    }
                }
            } // И шаблон очистится (Dispose) только когда мы закончим все попытки

            return null;
        }
    }
}