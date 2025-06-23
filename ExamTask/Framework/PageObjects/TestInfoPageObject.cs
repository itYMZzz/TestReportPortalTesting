using AngleSharp.Html.Dom;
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
        private readonly ILabel image = ElementFactory.GetLabel(By.CssSelector("img.thumbnail"), "Скриншот");

        private const string CommonInfoGroupLocator = "//*[@class = 'list-group-item' and contains(., '{0}')]";
        private const string GroupItemLocator = "//*[contains(@class, 'item-text')]";
        private const string TableElement = "//*[contains(@class, 'panel')][.//*[contains(text(), 'Logs')]]//*[@class = 'table']";


        public TestInfoPageObject() : base(
            By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Common info')]"), 
            "Test info page") { }

        public string GetLogs()
        {
            return LogsTextLabel.Text.Trim();
        }

        public TestModel GetTestModelInfo()
        {
            var (start, end, duration) = ParseTimeInfo(GetCommonInfoElementText("Time info"));

            var testModel = new TestModel()
            {
                ProjectName = GetCommonInfoElementText("Project name"),
                Name = GetCommonInfoElementText("Test name"),
                Method = GetCommonInfoElementText("Test method name"),
                StartTime = start.ToLocalTime(),
                EndTime = end,
                Duration = duration,
                Env = GetCommonInfoElementText("Environment"),
                Browser = GetCommonInfoElementText("Browser")
            };

            return testModel;
        }

        private string GetCommonInfoElementText(string elementName)
        {
            var fullLocator = string.Format(CommonInfoGroupLocator, elementName) + GroupItemLocator;
            return ElementFactory.GetTextBox(By.XPath(fullLocator), $"{elementName} text box").Text.Trim();
        }

        public (DateTime startTime, DateTime? endTime, TimeSpan? duration) ParseTimeInfo(string input)
        {
            DateTime startTime = DateTime.Now;
            DateTime? endTime = null;
            TimeSpan? duration = null;

            var lines = input.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                if (line.StartsWith("Start time:"))
                {
                    var value = line.Substring("Start time:".Length).Trim();
                    if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, out var dt))
                    {
                        if (dt.Kind == DateTimeKind.Unspecified)
                            startTime = DateTime.SpecifyKind(dt, DateTimeKind.Local);
                        else
                            startTime = dt.ToLocalTime();
                    }
                    
                }
                else if (line.StartsWith("End time:"))
                {
                    var value = line.Substring("End time:".Length).Trim();
                    if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, out var dt))
                        endTime = dt;
                    else
                    {
                        endTime = null;
                    }
                }
                else if (line.StartsWith("Duration"))
                {
                    var parts = line.Split(':', 2);
                    if (parts.Length == 2)
                    {
                        var durationStr = parts[1].Trim();
                        if (!string.IsNullOrEmpty(durationStr) &&
                            TimeSpan.TryParseExact(durationStr, @"hh\:mm\:ss\.fff", null, out var ts))
                        {
                            duration = ts;
                        }
                        else
                        {
                            duration = null;
                        }
                    }
                }
            }

            return (startTime, endTime, duration);
        }

        public string GetImageElement()
        {
            string srcValue = image.GetAttribute("src");

            if (srcValue.StartsWith("data:image"))
            {
                string base64String = srcValue.Substring(srcValue.IndexOf("base64,") + 7);

                return base64String;
            }
            return null;
        }
    }
}
