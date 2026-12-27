using System;
using System.IO;

namespace ChurchManagementSystem.Core
{
    /// <summary>Writes technical details to a file so that users see only plain messages.</summary>
    public static class Logger
    {
        private const long MaxBytes = 5 * 1024 * 1024;
        private static readonly object Gate = new object();

        public static string LogFile { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ChurchManagementStandalone", "logs", "app.log");

        public static void Log(Exception exception, string context = null)
        {
            Write("ERROR", (context == null ? "" : context + ": ") + exception);
        }

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        private static void Write(string level, string message)
        {
            try
            {
                lock (Gate)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(LogFile));
                    var file = new FileInfo(LogFile);
                    if (file.Exists && file.Length > MaxBytes)
                    {
                        string previous = LogFile + ".old";
                        File.Delete(previous);
                        File.Move(LogFile, previous);
                    }

                    File.AppendAllText(LogFile,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + level + "] " + message + Environment.NewLine);
                }
            }
            catch (Exception)
            {
                // Logging must never stop the application.
            }
        }
    }
}
