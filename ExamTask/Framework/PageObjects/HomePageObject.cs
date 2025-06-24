using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Models;
using OpenQA.Selenium;
using System.Text.RegularExpressions;

namespace Framework.PageObjects
{
    public class HomePageObject : Form
    {
        private readonly ITextBox RPVersionText = ElementFactory.GetTextBox(
            By.XPath("//*[contains(@class, 'footer-text')]"),
            "Reporting portal version");

        private readonly IButton AddProjectButton = ElementFactory.GetButton(
            By.XPath("//*[contains(@class, 'btn-primary') and contains(text(), 'Add')]"),
            "Add project button");

        private const string ProjectsListXPath = "//*[@class = 'list-group']//*";
        private const string LinkAttributeName = "href";

        public HomePageObject() : base(By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Available projects')]"), "Home Page") { }

        public List<ProjectModel>GetProjects()
        {
            var elements = GetElementList<ILabel>(ProjectsListXPath);

            var projects = elements.Select(element => new ProjectModel
            {
                ProjectId = GetProjectId(element.Text),
                ProjectName = element.Text,
            }).ToList();

            return projects;
        }

        public void ClickOnAddProject() => AddProjectButton.Click();

        public string GetVariantNum()
        {

            if (string.IsNullOrWhiteSpace(RPVersionText.Text))
            {
                return null;
            }

            var match = Regex.Match(RPVersionText.Text, @"(?i)version:\s*(\d+)");

            return match.Success ? match.Groups[1].Value : null;
        }

        public void GoToProjectPage(string name)
        {
            var projectsList = GetElementList<ILabel>(ProjectsListXPath);

            foreach(var project in projectsList)
            {
                if(project.GetText().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    project.Click();
                    break;
                }
            }
        }

        public string GetProjectId(string name)
        {
            var projectsList = GetElementList<ILabel>(ProjectsListXPath);
            string? projectId = null;

            foreach (var project in projectsList)
            {
                if (project.GetText().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    string href = project.GetAttribute(LinkAttributeName);

                    var match = Regex.Match(href, @"projectId=(\d+)");
                    if (match.Success)
                    {
                        projectId = match.Groups[1].Value;
                        return projectId;
                    }
                }
            }

            return projectId;
        }

        private List<T> GetElementList<T>(string xpath) where T : IElement
        {
            return ElementFactory.FindElements<T>(By.XPath(xpath), "Список элементов").ToList();
        }
    }
}
