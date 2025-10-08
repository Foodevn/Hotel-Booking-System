using System;
using System.IO;
using System.Text;

namespace Models
{
    /// <summary>
    /// Logger class sử dụng Singleton Pattern
    /// Đảm bảo chỉ có một instance duy nhất trong toàn bộ ứng dụng
    /// </summary>
    public sealed class Logger
    {
        // Instance duy nhất (thread-safe)
        private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());

        // Lock object để đảm bảo thread-safe khi ghi file
        private static readonly object _lock = new object();

        // Đường dẫn file log
        private readonly string _logFilePath;
        private readonly string _logDirectory;

        // Private constructor để ngăn tạo instance từ bên ngoài
        private Logger()
        {
            _logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            // Tạo thư mục Logs nếu chưa tồn tại
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }

            // Tạo file log theo ngày
            string fileName = $"log_{DateTime.Now:yyyyMMdd}.txt";
            _logFilePath = Path.Combine(_logDirectory, fileName);
        }

        // Public static property để truy cập instance
        public static Logger Instance => _instance.Value;

        /// <summary>
        /// Ghi log với mức độ INFO
        /// </summary>
        public void LogInfo(string message, string source = "")
        {
            WriteLog("INFO", message, source);
        }

        /// <summary>
        /// Ghi log với mức độ WARNING
        /// </summary>
        public void LogWarning(string message, string source = "")
        {
            WriteLog("WARNING", message, source);
        }

        /// <summary>
        /// Ghi log với mức độ ERROR
        /// </summary>
        public void LogError(string message, string source = "", Exception? exception = null)
        {
            string errorMessage = message;
            if (exception != null)
            {
                errorMessage += $"\nException: {exception.Message}\nStackTrace: {exception.StackTrace}";
            }
            WriteLog("ERROR", errorMessage, source);
        }

        /// <summary>
        /// Ghi log với mức độ DEBUG
        /// </summary>
        public void LogDebug(string message, string source = "")
        {
            WriteLog("DEBUG", message, source);
        }

        /// <summary>
        /// Ghi log cho authentication/authorization
        /// </summary>
        public void LogAuth(string action, string userId, string email, bool success)
        {
            string message = $"User: {email} (ID: {userId}) - Action: {action} - Status: {(success ? "SUCCESS" : "FAILED")}";
            WriteLog("AUTH", message, "Authentication");
        }

        /// <summary>
        /// Ghi log cho database operations
        /// </summary>
        public void LogDatabase(string operation, string table, string details = "")
        {
            string message = $"Operation: {operation} - Table: {table}";
            if (!string.IsNullOrEmpty(details))
            {
                message += $" - Details: {details}";
            }
            WriteLog("DATABASE", message, "DataAccess");
        }

        /// <summary>
        /// Ghi log cho user actions
        /// </summary>
        public void LogUserAction(string userId, string userName, string action, string details = "")
        {
            string message = $"User: {userName} (ID: {userId}) - Action: {action}";
            if (!string.IsNullOrEmpty(details))
            {
                message += $" - {details}";
            }
            WriteLog("USER_ACTION", message, "UserActivity");
        }

        /// <summary>
        /// Phương thức private để ghi log vào file
        /// </summary>
        private void WriteLog(string level, string message, string source)
        {
            lock (_lock)
            {
                try
                {
                    StringBuilder logEntry = new StringBuilder();
                    logEntry.AppendLine("========================================");
                    logEntry.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                    logEntry.AppendLine($"Level: {level}");

                    if (!string.IsNullOrEmpty(source))
                    {
                        logEntry.AppendLine($"Source: {source}");
                    }

                    logEntry.AppendLine($"Message: {message}");
                    logEntry.AppendLine("========================================");
                    logEntry.AppendLine();

                    // Ghi vào file
                    File.AppendAllText(_logFilePath, logEntry.ToString());

                    // Ghi ra console (cho development)
                    Console.WriteLine(logEntry.ToString());
                }
                catch (Exception ex)
                {
                    // Nếu không ghi được log vào file, ghi ra console
                    Console.WriteLine($"Failed to write log: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Lấy tất cả logs của ngày hiện tại
        /// </summary>
        public string GetTodayLogs()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    return File.ReadAllText(_logFilePath);
                }
                return "No logs found for today.";
            }
            catch (Exception ex)
            {
                return $"Error reading logs: {ex.Message}";
            }
        }

        /// <summary>
        /// Lấy logs theo ngày cụ thể
        /// </summary>
        public string GetLogsByDate(DateTime date)
        {
            try
            {
                string fileName = $"log_{date:yyyyMMdd}.txt";
                string filePath = Path.Combine(_logDirectory, fileName);

                if (File.Exists(filePath))
                {
                    return File.ReadAllText(filePath);
                }
                return $"No logs found for {date:yyyy-MM-dd}.";
            }
            catch (Exception ex)
            {
                return $"Error reading logs: {ex.Message}";
            }
        }

        /// <summary>
        /// Xóa logs cũ hơn số ngày chỉ định
        /// </summary>
        public void CleanOldLogs(int daysToKeep = 30)
        {
            try
            {
                var files = Directory.GetFiles(_logDirectory, "log_*.txt");
                DateTime cutoffDate = DateTime.Now.AddDays(-daysToKeep);

                foreach (var file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(file);
                        LogInfo($"Deleted old log file: {fileInfo.Name}", "Logger");
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("Failed to clean old logs", "Logger", ex);
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả file logs
        /// </summary>
        public string[] GetAllLogFiles()
        {
            try
            {
                return Directory.GetFiles(_logDirectory, "log_*.txt");
            }
            catch
            {
                return Array.Empty<string>();
            }
        }
    }
}
