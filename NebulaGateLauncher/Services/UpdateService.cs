using System;
using System.IO;

namespace NebulaGateLauncher.Services
{
    public static class UpdateService
    {
        private static string serverFolder = "Server";
        private static string gameFolder = "Game";

        public static bool CheckAndUpdate(Action<string> log = null)
        {
            void WriteLog(string text)
            {
                if (log != null)
                    log(text);
            }

            string serverVersionPath = Path.Combine(serverFolder, "version.txt");
            string localVersionPath = Path.Combine(gameFolder, "version.txt");

            if (!File.Exists(serverVersionPath))
            {
                WriteLog("Server/version.txt не найден.");
                return false;
            }

            string serverVersion = File.ReadAllText(serverVersionPath).Trim();
            string localVersion = "0";

            if (File.Exists(localVersionPath))
                localVersion = File.ReadAllText(localVersionPath).Trim();

            WriteLog("Локальная версия: " + localVersion);
            WriteLog("Серверная версия: " + serverVersion);

            if (serverVersion == localVersion)
            {
                WriteLog("Обновление не требуется.");
                return false;
            }

            WriteLog("Начато обновление...");

            if (Directory.Exists(gameFolder))
                Directory.Delete(gameFolder, true);

            CopyDirectory(serverFolder, gameFolder);

            WriteLog("Обновление завершено.");
            return true;
        }

        private static void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destDir, name);
                File.Copy(file, dest, true);
            }

            foreach (string folder in Directory.GetDirectories(sourceDir))
            {
                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destDir, name);
                CopyDirectory(folder, dest);
            }
        }
    }
}
