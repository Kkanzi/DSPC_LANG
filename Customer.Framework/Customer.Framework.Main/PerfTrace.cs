using System;
using System.IO;

namespace Customer.Framework.Main
{
    internal static class PerfTrace
    {
        private static readonly object SyncLock = new object();
        private static readonly string LogPath = Path.Combine(Path.GetTempPath(), "HDDSPC_perf.log");

        public static void Log(string category, string message)
        {
            try
            {
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\t[{category}]\t{message}";

                lock (SyncLock)
                {
                    File.AppendAllText(LogPath, line + Environment.NewLine);
                }
            }
            catch
            {
                // 성능 로그 실패는 본 기능에 영향 주지 않도록 무시
            }
        }

        public static string GetLogPath()
        {
            return LogPath;
        }
    }
}