using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace GGE.Security
{
    public static class AntiDump
    {
        // Импорт для изменения прав доступа к памяти
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualProtect(IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

        /// <summary>
        /// Метод для "прогрева" (Pre-JIT) методов класса. 
        /// Вызывать ДО затирания памяти.
        /// </summary>
        public static void PrepareMethods(Type type)
        {
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
            {
                if (method.IsAbstract || method.ContainsGenericParameters) continue;
                RuntimeHelpers.PrepareMethod(method.MethodHandle);
            }
        }

        /// <summary>
        /// Стирает заголовки PE-файла, чтобы мешать дамперам.
        /// </summary>
        public static unsafe void ProtectMemory()
        {
            try
            {
                IntPtr baseAddress = Process.GetCurrentProcess().MainModule.BaseAddress;
                uint oldProtect;

                // 1. Затирание сигнатуры MZ (первые 2 байта)
                if (VirtualProtect(baseAddress, (UIntPtr)2, 0x40, out oldProtect))
                {
                    byte* ptr = (byte*)baseAddress.ToPointer();
                    ptr[0] = 0; ptr[1] = 0;
                    VirtualProtect(baseAddress, (UIntPtr)2, oldProtect, out oldProtect);
                }

                // 2. Находим PE заголовок и затираем сигнатуру PE\0\0 (4 байта)
                int peOffset = *(int*)(baseAddress + 0x3C);
                IntPtr peHeader = baseAddress + peOffset;
                if (VirtualProtect(peHeader, (UIntPtr)4, 0x40, out oldProtect))
                {
                    byte* ptr = (byte*)peHeader.ToPointer();
                    ptr[0] = 0; ptr[1] = 0; ptr[2] = 0; ptr[3] = 0;
                    VirtualProtect(peHeader, (UIntPtr)4, oldProtect, out oldProtect);
                }

                // Таблицу секций оставляем нетронутой, чтобы CLR мог читать метаданные!
            }
            catch { }
        }
    }
}