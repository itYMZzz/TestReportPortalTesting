using AngleSharp.Dom;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class TestInfoPageObject : Form
    {
        private readonly ILabel LogsTextLabel = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'panel')][.//*[contains(text(), 'Logs')]]//*[@class = 'table']"),
            "Log text box");

        private const string TableElement = "//*[contains(@class, 'panel')][.//*[contains(text(), 'Logs')]]//*[@class = 'table']";

        public TestInfoPageObject() : base(
            By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Common info')]"), 
            "Test info page") { }

        public string GetLogs()
        {
            return LogsTextLabel.Text.Trim();
        }
    }
}
