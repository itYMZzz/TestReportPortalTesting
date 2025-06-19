using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Utils;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class HomePageObject : Form
    {
        private readonly ITextBox RPVersionText = ElementFactory.GetTextBox(
            By.XPath("//*[contains(@class, 'footer-text')]"),
            "Reporting portal version");

        public HomePageObject() : base(By.XPath("//*[contains(@data-target, '#addProject')]"), "Home Page") { }

        public string GetVariantNum()
        {
            return TextManager.ExtractVersionNumber(RPVersionText.Text);
        }
    }
}
