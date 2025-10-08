using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using System;
using System.IO;
using System.Linq;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LogController : Controller
    {
        // GET: Log/Index
        public IActionResult Index(string? date)
        {
            var model = new LogViewModel();

            try
            {
                // Lấy danh sách tất cả file logs
                var logFiles = Logger.Instance.GetAllLogFiles();
                model.AvailableLogFiles = logFiles
                    .Select(f => Path.GetFileNameWithoutExtension(f).Replace("log_", ""))
                    .OrderByDescending(f => f)
                    .ToList();

                // Lấy logs theo ngày được chọn hoặc ngày hiện tại
                DateTime selectedDate;
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out selectedDate))
                {
                    model.SelectedDate = selectedDate.ToString("yyyy-MM-dd");
                    model.LogContent = Logger.Instance.GetLogsByDate(selectedDate);
                }
                else
                {
                    model.SelectedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    model.LogContent = Logger.Instance.GetTodayLogs();
                }

                // Tính toán thông tin file
                if (!string.IsNullOrEmpty(model.LogContent) && model.LogContent != "No logs found for today.")
                {
                    model.TotalLines = model.LogContent.Split('\n').Length;
                    model.FileSizeInBytes = System.Text.Encoding.UTF8.GetByteCount(model.LogContent);
                }

                Logger.Instance.LogUserAction(
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown",
                    User.Identity?.Name ?? "Unknown",
                    "View Logs",
                    $"Viewed logs for date: {model.SelectedDate}"
                );
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error loading logs", "LogController", ex);
                model.LogContent = $"Error loading logs: {ex.Message}";
            }

            return View(model);
        }

        // GET: Log/Download
        public IActionResult Download(string date)
        {
            try
            {
                DateTime selectedDate;
                if (!DateTime.TryParse(date, out selectedDate))
                {
                    selectedDate = DateTime.Now;
                }

                string logContent = Logger.Instance.GetLogsByDate(selectedDate);

                if (logContent.StartsWith("No logs found") || logContent.StartsWith("Error"))
                {
                    TempData["ErrorMessage"] = logContent;
                    return RedirectToAction("Index");
                }

                var bytes = System.Text.Encoding.UTF8.GetBytes(logContent);
                var fileName = $"log_{selectedDate:yyyyMMdd}.txt";

                Logger.Instance.LogUserAction(
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown",
                    User.Identity?.Name ?? "Unknown",
                    "Download Log",
                    $"Downloaded log file: {fileName}"
                );

                return File(bytes, "text/plain", fileName);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error downloading log", "LogController", ex);
                TempData["ErrorMessage"] = $"Error downloading log: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // POST: Log/CleanOldLogs
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CleanOldLogs(int daysToKeep = 30)
        {
            try
            {
                Logger.Instance.LogUserAction(
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown",
                    User.Identity?.Name ?? "Unknown",
                    "Clean Old Logs",
                    $"Cleaning logs older than {daysToKeep} days"
                );

                Logger.Instance.CleanOldLogs(daysToKeep);
                TempData["SuccessMessage"] = $"Đã xóa các log cũ hơn {daysToKeep} ngày thành công!";
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error cleaning old logs", "LogController", ex);
                TempData["ErrorMessage"] = $"Lỗi khi xóa logs: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // GET: Log/Search
        public IActionResult Search(string keyword, string date)
        {
            var model = new LogViewModel();

            try
            {
                DateTime selectedDate;
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out selectedDate))
                {
                    model.SelectedDate = selectedDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    selectedDate = DateTime.Now;
                    model.SelectedDate = DateTime.Now.ToString("yyyy-MM-dd");
                }

                string fullLog = Logger.Instance.GetLogsByDate(selectedDate);

                if (!string.IsNullOrEmpty(keyword) && !fullLog.StartsWith("No logs") && !fullLog.StartsWith("Error"))
                {
                    var lines = fullLog.Split('\n');
                    var filteredLines = lines.Where(line => line.Contains(keyword, StringComparison.OrdinalIgnoreCase));
                    model.LogContent = string.Join('\n', filteredLines);

                    if (string.IsNullOrWhiteSpace(model.LogContent))
                    {
                        model.LogContent = $"Không tìm thấy kết quả cho từ khóa: {keyword}";
                    }
                }
                else
                {
                    model.LogContent = fullLog;
                }

                model.TotalLines = model.LogContent.Split('\n').Length;
                model.FileSizeInBytes = System.Text.Encoding.UTF8.GetByteCount(model.LogContent);

                // Lấy danh sách file logs
                var logFiles = Logger.Instance.GetAllLogFiles();
                model.AvailableLogFiles = logFiles
                    .Select(f => Path.GetFileNameWithoutExtension(f).Replace("log_", ""))
                    .OrderByDescending(f => f)
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error searching logs", "LogController", ex);
                model.LogContent = $"Error searching logs: {ex.Message}";
            }

            return View("Index", model);
        }
    }
}
