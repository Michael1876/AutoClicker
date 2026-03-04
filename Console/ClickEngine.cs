using System;
using System.Collections.Generic;
using System.Threading;
using WindowsInput;

namespace KeyAuth
{
    public class ClickEngine
    {
        private readonly InputSimulator _sim = new InputSimulator();
        private readonly Dictionary<string, DateTime> _lastClickTimes = new Dictionary<string, DateTime>();

        public bool ClickImage(string imageKey)
        {
            if (imageKey == "special" && !CheckCooldown(imageKey)) return false;

            var pos = ImageFinder.FindImage(imageKey);
            if (pos.HasValue)
            {
                double x = (pos.Value.X * 65535.0) / 1920.0;
                double y = (pos.Value.Y * 65535.0) / 1080.0;

                _sim.Mouse.MoveMouseToPositionOnVirtualDesktop(x, y);
                _sim.Mouse.LeftButtonClick();

                _lastClickTimes[imageKey] = DateTime.Now;
                Thread.Sleep(Config.ClickDelayMs);
                return true;
            }
            return false;
        }

        private bool CheckCooldown(string imageKey)
        {
            DateTime lastTime;
            if (!_lastClickTimes.TryGetValue(imageKey, out lastTime)) return true;
            return (DateTime.Now - lastTime).TotalSeconds >= Config.MinSpecialInterval;
        }
    }
}

