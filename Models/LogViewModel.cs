using System;
using System.Collections.Generic;

namespace Models
{
    public interface ILogView
    {
        string SelectedDate { get; set; }
        string LogContent { get; set; }
        List<string> AvailableLogFiles { get; set; }
        int TotalLines { get; set; }
        long FileSizeInBytes { get; set; }
        string FileSizeFormatted { get; }
        string FormattedLogContent();
    }

    public class LogViewModel : ILogView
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

        public virtual string FormattedLogContent()
        {
            return LogContent.Replace("\n", "<br/>");
        }
    }

    public class LogViewModelDecorator : ILogView
    {
        protected readonly ILogView _logView;
        public LogViewModelDecorator(ILogView logView)
        {
            _logView = logView;
        }

        public virtual string SelectedDate
        {
            get => _logView.SelectedDate;
            set => _logView.SelectedDate = value;
        }
        public virtual string LogContent
        {
            get => _logView.LogContent;
            set => _logView.LogContent = value;
        }
        public virtual List<string> AvailableLogFiles
        {
            get => _logView.AvailableLogFiles;
            set => _logView.AvailableLogFiles = value;
        }
        public virtual int TotalLines
        {
            get => _logView.TotalLines;
            set => _logView.TotalLines = value;
        }
        public virtual long FileSizeInBytes
        {
            get => _logView.FileSizeInBytes;
            set => _logView.FileSizeInBytes = value;
        }
        public virtual string FileSizeFormatted => _logView.FileSizeFormatted;

        public virtual string FormattedLogContent()
        {
            return _logView.FormattedLogContent();
        }
    }

    public class HtmlLogViewDecorator : LogViewModelDecorator
    {
        public HtmlLogViewDecorator(ILogView logView) : base(logView) { }

        public override string FormattedLogContent()
        {
            var content = base.FormattedLogContent();
            return $"<pre>{System.Net.WebUtility.HtmlEncode(content)}</pre>";
        }
    }
}