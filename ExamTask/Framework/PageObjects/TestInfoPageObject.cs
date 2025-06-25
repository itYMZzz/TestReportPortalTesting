using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Constants;
using Framework.Models;
using Framework.Utils;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class TestInfoPageObject : Form
    {
        private readonly ILabel LogsTextLabel = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'panel')][.//*[contains(text(), 'Logs')]]//*[@class = 'table']"),
            "Log text box");
        private readonly ILabel LogImage = ElementFactory.GetLabel(
            By.CssSelector("img.thumbnail"), 
            "Log image");

        private const string CommonInfoGroupLocator = "//*[@class ='list-group-item' and contains(., '{0}')]";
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
        
        

        public TestInfoPageObject() : base(
            By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Common info')]"), 
            "Test info page") { }

        public string GetLogs()
        {
            return LogsTextLabel.Text.Trim();
        }

        public TestModel GetTestModelInfo()
        {
            var elementText = GetCommonInfoElementText(TimeInfoRowName);
            
            var (start, end, duration) = TimeInfoParser.ParseTimeInfo(
                StartTimeRowName,
                EndTimeRowName,
                DurationRowName,
                elementText);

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

        public string GetLogImage()
        {
            var srcValue = LogImage.GetAttribute(RPPageObjectsConstants.ImageSrcAttributeName);

            return ImageManager.GetImageBase64FromSrc(srcValue);
        }
        
        private string GetCommonInfoElementText(string elementName)
        {
            var fullLocator = string.Format(CommonInfoGroupLocator, elementName) + GroupItemLocator;

            return ElementFactory.GetTextBox(By.XPath(fullLocator), $"{elementName} text box").Text.Trim();
        }
    }
}
