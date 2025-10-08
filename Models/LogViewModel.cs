using System;
using System.Collections.Generic;

namespace Models
{
    public class LogViewModel
    {
        public string SelectedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
        public string LogContent { get; set; } = string.Empty;
        public List<string> AvailableLogFiles { get; set; } = new List<string>();
        public int TotalLines { get; set; }
        public long FileSizeInBytes { get; set; }

        public string FileSizeFormatted
        {
            get
            {
                if (FileSizeInBytes < 1024)
                    return $"{FileSizeInBytes} bytes";
                else if (FileSizeInBytes < 1024 * 1024)
                    return $"{FileSizeInBytes / 1024.0:F2} KB";
                else
                    return $"{FileSizeInBytes / (1024.0 * 1024.0):F2} MB";
            }
        }
    }
}
