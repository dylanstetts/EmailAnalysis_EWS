using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EWSEmailAnalyzer.Services
{
    public class HttpLogger
    {
        private readonly string _logFilePath;
        private static readonly object _lockObject = new object();

        public HttpLogger(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public void LogRequest(string method, string url, string headers, string body)
        {
            var logEntry = new StringBuilder();
            logEntry.AppendLine($"=== REQUEST @ {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ===");
            logEntry.AppendLine($"{method} {url}");
            logEntry.AppendLine("HEADERS:");
            logEntry.AppendLine(headers);
            if (!string.IsNullOrEmpty(body))
            {
                logEntry.AppendLine("BODY:");
                logEntry.AppendLine(body);
            }
            logEntry.AppendLine();

            WriteToLog(logEntry.ToString());
        }

        public void LogResponse(int statusCode, string headers, string body)
        {
            var logEntry = new StringBuilder();
            logEntry.AppendLine($"=== RESPONSE @ {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ===");
            logEntry.AppendLine($"Status Code: {statusCode}");
            logEntry.AppendLine("HEADERS:");
            logEntry.AppendLine(headers);
            if (!string.IsNullOrEmpty(body))
            {
                logEntry.AppendLine("BODY:");
                logEntry.AppendLine(body);
            }
            logEntry.AppendLine(new string('-', 80));
            logEntry.AppendLine();

            WriteToLog(logEntry.ToString());
        }

        public void LogError(string error)
        {
            var logEntry = new StringBuilder();
            logEntry.AppendLine($"=== ERROR @ {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ===");
            logEntry.AppendLine(error);
            logEntry.AppendLine(new string('-', 80));
            logEntry.AppendLine();

            WriteToLog(logEntry.ToString());
        }

        private void WriteToLog(string content)
        {
            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(_logFilePath, content);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write to log: {ex.Message}");
                }
            }
        }
    }
}
