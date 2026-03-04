using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace GGE.Security
{
    public static class AntiDebug
    {
        // Импортируем системные функции Windows
        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        private static extern bool CheckRemoteDebuggerPresent(IntPtr hProcess, ref bool isDebuggerPresent);

        [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
        private static extern bool IsDebuggerPresent();

        /// <summary>
        /// Проверяет наличие отладчика. Возвращает true, если обнаружен взлом.
        /// </summary>
        public static bool CheckDebugger()
        {
            try
            {
                // 1. Стандартная проверка Windows (ловит базовые отладчики)
                if (IsDebuggerPresent())
                {
                    return true;
                }

                // 2. Проверка удаленного отладчика (ловит более продвинутые инструменты)
                bool isDebuggerAttached = false;
                CheckRemoteDebuggerPresent(Process.GetCurrentProcess().Handle, ref isDebuggerAttached);

                if (isDebuggerAttached)
                {
                    return true;
                }

                // 3. Проверка на наличие прикрепленного отладчика .NET (dnSpy, Visual Studio)
                if (Debugger.IsAttached)
                {
                    return true;
                }

                return false;
            }
            catch
            {
                // Если что-то пошло не так при проверке (например, перехвачены API),
                // лучше считать это угрозой.
                return true;
            }
        }
    }
}