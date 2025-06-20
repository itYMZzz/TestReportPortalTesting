using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Framework.PageObjects.Forms
{
    public class AddProjectForm : Form
    {
        private readonly ILabel ProjectNameInputField = ElementFactory.GetLabel(
            By.XPath("//*[@id = 'projectName']"), "Project name input field");

        private readonly IButton SubmitFormButton = ElementFactory.GetButton(
            By.XPath("//*[@type= 'submit']"), "Submit form button");

        private readonly ITextBox AlertSuccessTextBox = ElementFactory.GetTextBox(
            By.XPath("//*[contains(@class, 'alert-success')]"), "Alert success");

        public AddProjectForm() : base(By.XPath("//*[@id = 'addProjectForm']"), "Add project form") { }

        public void SetProjectName(string projectName) => ProjectNameInputField.SendKeys(projectName);
        
        public void SubmitForm() => SubmitFormButton.Click();

        public bool IsAlertSuccessAppear()
        {
            return AlertSuccessTextBox.State.WaitForDisplayed();
        }
    }
}
