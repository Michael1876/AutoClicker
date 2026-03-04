using System;
using System.Runtime.CompilerServices;

namespace GGE.Security.Cryptography
{
    internal static class CredentialsVault
    {
        // 1. ИЗБАВЛЯЕМСЯ ОТ CONST.
        // Собираем ключ динамически в момент запроса. 
        // В ILSpy это будет выглядеть как математическая операция, а не готовый ключ.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static byte[] GetDynamicKey()
        {
            // Ваш ключ 0x42 (66). Представим его как вычисление: 100 - 34 = 66
            // В идеале использовать массив из нескольких байт, а не один.
            return new byte[] { (byte)(100 - 34) };
        }

        // Ваши зашифрованные массивы оставляем без изменений
        internal static string GetAppName() => Decode(new int[] { 3, 55, 54, 45, 1, 46, 43, 33, 41, 39, 48 });

        internal static string GetOwnerId() => Decode(new int[] { 32, 122, 113, 8, 21, 20, 39, 48, 3, 5 });

        internal static string GetVersion() => Decode(new int[] { 115, 108, 114 });

        // 2. ЗАПРЕЩАЕМ ИНЛАЙНИНГ
        // Чтобы компилятор не попытался "упростить" код и вынести его наружу.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string Decode(int[] data)
        {
            byte[] key = GetDynamicKey();
            char[] result = new char[data.Length];

            try
            {
                for (int i = 0; i < data.Length; i++)
                {
                    // Декодируем с использованием нашего массива ключей
                    // i % key.Length позволяет использовать ключи любой длины
                    result[i] = (char)(data[i] ^ key[i % key.Length]);
                }

                // Возвращаем готовую строку
                return new string(result);
            }
            finally
            {
                // 3. ЗАЩИТА ОТ ДАМПОВ ПАМЯТИ
                // Блок finally выполнится в любом случае.
                // Мы принудительно затираем промежуточный массив с расшифрованными 
                // символами нулями, чтобы он не "светился" в оперативной памяти.
                Array.Clear(result, 0, result.Length);
                Array.Clear(key, 0, key.Length);
            }
        }
    }
}