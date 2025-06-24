using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Models;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class TestInfoPageObject : Form
    {
        private readonly ILabel LogsTextLabel = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'panel')][.//*[contains(text(), 'Logs')]]//*[@class = 'table']"),
            "Log text box");
        private readonly ILabel image = ElementFactory.GetLabel(
            By.CssSelector("img.thumbnail"), 
            "Screenshot");

        private const string CommonInfoGroupLocator = "//*[@class = 'list-group-item' and contains(., '{0}')]";
        private const string GroupItemLocator = "//*[contains(@class, 'item-text')]";
        
        private const string ProjectNameRowName = "Project name";
        private const string TestNameRowName = "Test name";
        private const string MethodRowName = "Test method name";
        private const string TimeInfoRowName = "Time info";
        private const string StartTimeRowName = "Start time:";
        private const string EndTimeRowName = "End time:";
        private const string DurationRowName = "Duration";
        private const string EnvRowName = "Environment";
        private const string BrowserRowName = "Browser";
        
        private const string TimeSpanFormat = @"hh\:mm\:ss\.fff";
        private const string Base64Marker = "base64,";
        private const string DataUriPrefix = "data:image";
        private const string ImageSrcAttribute = "src";

        public TestInfoPageObject() : base(
            By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Common info')]"), 
            "Test info page") { }

        public string GetLogs()
        {
            return LogsTextLabel.Text.Trim();
        }

        public TestModel GetTestModelInfo()
        {
            var (start, end, duration) = ParseTimeInfo(GetCommonInfoElementText(TimeInfoRowName));

            var testModel = new TestModel()
            {
                ProjectName = GetCommonInfoElementText(ProjectNameRowName),
                Name = GetCommonInfoElementText(TestNameRowName),
                Method = GetCommonInfoElementText(MethodRowName),
                StartTime = start.ToLocalTime(),
                EndTime = end,
                Duration = duration,
                Env = GetCommonInfoElementText(EnvRowName),
                Browser = GetCommonInfoElementText(BrowserRowName)
            };

            return testModel;
        }

        public string GetImageElement()
        {
            var srcValue = image.GetAttribute(ImageSrcAttribute);

            if (srcValue.StartsWith(DataUriPrefix))
            {
                var base64String = srcValue.Substring(srcValue.IndexOf(Base64Marker) + Base64Marker.Length);

                return base64String;
            }
            return null;
        }
        
        private string GetCommonInfoElementText(string elementName)
        {
            var fullLocator = string.Format(CommonInfoGroupLocator, elementName) + GroupItemLocator;

            return ElementFactory.GetTextBox(By.XPath(fullLocator), $"{elementName} text box").Text.Trim();
        }

        private (DateTime startTime, DateTime? endTime, TimeSpan? duration) ParseTimeInfo(string input)
        {
            DateTime startTime = DateTime.Now;
            DateTime? endTime = null;
            TimeSpan? duration = null;

            var lines = input.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                TryParseDateTimeLine(line, StartTimeRowName, dateTime =>
                {
                    startTime = dateTime.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(dateTime, DateTimeKind.Local)
                        : dateTime.ToLocalTime();
                });

                TryParseDateTimeLine(line,EndTimeRowName, dateTime =>
                {
                    endTime = dateTime;
                });

                TryParseDurationLine(line, DurationRowName, timeSpan =>
                {
                    duration = timeSpan;
                });
            }

            return (startTime, endTime, duration);
        }

        private void TryParseDateTimeLine(string line, string prefix, Action<DateTime> assignAction)
        {
            if (line.StartsWith(prefix))
            {
                var value = line.Substring(prefix.Length).Trim();
                if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, out var dateTime))
                {
                    assignAction(dateTime);
                }
            }
        }

        private void TryParseDurationLine(string line, string prefix, Action<TimeSpan> assignAction)
        {
            if (line.StartsWith(prefix))
            {
                var parts = line.Split(':', 2);
                if (parts.Length == 2)
                {
                    var durationStr = parts[1].Trim();
                    if (!string.IsNullOrEmpty(durationStr) &&
                        TimeSpan.TryParseExact(durationStr, TimeSpanFormat, null, out var timeSpan))
                    {
                        assignAction(timeSpan);
                    }
                }
            }
        }
    }
}
