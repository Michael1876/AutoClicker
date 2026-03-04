using GGE.Security.Cryptography;

namespace GGE.Security
{
    public class SecurityFacade
    {
        private readonly api _keyAuthApi;

        public string CurrentHwid { get; private set; }

        public SecurityFacade()
        {
            // Обращаемся к классу шифрования, который скрыт в соседней папке
            _keyAuthApi = new api(
                name: CredentialsVault.GetAppName(),
                ownerid: CredentialsVault.GetOwnerId(),
                version: CredentialsVault.GetVersion()
            );
        }

        public bool Initialize(out string errorMessage)
        {
            errorMessage = string.Empty;

            // 1. СНАЧАЛА ПОДКЛЮЧЕНИЕ К KEYAUTH
            _keyAuthApi.init();
            AntiDump.ProtectMemory();

            if (!_keyAuthApi.response.success)
            {
                errorMessage = _keyAuthApi.response.message;
                return false;
            }

            return true;
        }

        public AuthToken TryAuthenticate(string licenseKey, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(licenseKey)) { errorMessage = "Ключ пуст."; return null; }

            _keyAuthApi.license(licenseKey);
            if (_keyAuthApi.response.success)
            {
                CurrentHwid = _keyAuthApi.user_data.hwid;

                return new AuthToken("session_ok", CurrentHwid);
            }

            errorMessage = _keyAuthApi.response.message;
            return null;
        }
    }
}


/*using System;
using System.Threading;

namespace GGE.Security
{
    public class SecurityFacade
    {
        private readonly api _keyAuthApi;

        private readonly string _appName = "AutoClicker";
        private readonly string _ownerId = "b83JWVerAG";
        private readonly string _version = "1.0";

        public string CurrentHwid { get; private set; }

        public SecurityFacade()
        {
            _keyAuthApi = new api(name: _appName, ownerid: _ownerId, version: _version);
        }

        public bool Initialize(out string errorMessage)
        {
            errorMessage = string.Empty;

            // 1. Сразу стираем заголовок из памяти, чтобы нас не сдампили
            //AntiDump.ProtectMemory();

            // 2. Проверяем, не запущен ли бот уже под отладчиком
            /*if (AntiDebug.CheckDebugger())
            {
                errorMessage = "Обнаружен отладчик! Запуск запрещен.";
                return false;
            }*/

// 3. Инициализация KeyAuth
/*_keyAuthApi.init();
            if (!_keyAuthApi.response.success)
            {
                errorMessage = _keyAuthApi.response.message;
                return false;
            }

            return true;
        }

        public bool TryAuthenticate(string licenseKey, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(licenseKey)) { errorMessage = "Ключ пуст."; return false; }

            _keyAuthApi.license(licenseKey);
            if (_keyAuthApi.response.success)
            {
                CurrentHwid = _keyAuthApi.user_data.hwid;
                return true;
            }

            errorMessage = _keyAuthApi.response.message;
            return false;
        }

        /*public void StartBackgroundMonitoring()
        {
            Thread monitorThread = new Thread(() =>
            {
                while (true)
                {
                    // Проверяем отладчик каждые 3 секунды
                    Thread.Sleep(3000);

                    if (AntiDebug.CheckDebugger())
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[!] ОБНАРУЖЕНА ПОПЫТКА ВЗЛОМА (ОТЛАДЧИК). ПРОГРАММА БУДЕТ ЗАКРЫТА.");
                        Environment.Exit(0);
                    }

                    // Проверяем сессию KeyAuth по таймеру
                    if (DateTime.Now.Second == 0)
                    {
                        _keyAuthApi.check();
                        if (!_keyAuthApi.response.success)
                        {
                            Environment.Exit(0);
                        }
                    }
                }
            });

            monitorThread.IsBackground = true;
            monitorThread.Start();
        }*/
    //}
//}