using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Constants;
using Framework.CustomWrappers;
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

        private const string ProjectsListXPath = "//*[@class ='list-group']//*";
        private const string VersionRegexPattern = @"(?i)version:\s*(\d+)";
        private const string ProjectIdRegexPattern = @"projectId=(\d+)";

        private const int ProjectIdGroupIndex = 1;
        private const int VariantGroupIndex = 1;

        public HomePageObject() : base(
            By.XPath("//*[contains(@class, 'panel-heading') and contains(text(), 'Available projects')]"), 
            "Home Page") { }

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

            var match = Regex.Match(RPVersionText.Text, VersionRegexPattern);

            return match.Success ? match.Groups[VariantGroupIndex].Value : null;
        }

        public void GoToProjectPage(string name)
        {
            var projectsList = GetElementList<ILabel>(ProjectsListXPath);

            var searchedProject = projectsList.FirstOrDefault(project => project.GetText().Equals(name, StringComparison.OrdinalIgnoreCase)) ??
            throw CustomLogger.LogAndThrow(new ArgumentException($"Не найден проект с именем {name}"));

            searchedProject.Click();
        }

        public string? GetProjectId(string name)
        {
            var project = GetElementList<ILabel>(ProjectsListXPath)
                .FirstOrDefault(project => project.GetText().Equals(name, StringComparison.OrdinalIgnoreCase));

            if (project == null)
            {
                return null;
            }

            var href = project.GetAttribute(WebElementsAttributes.LinkAttributeName);
            var match = Regex.Match(href, ProjectIdRegexPattern);

            return match.Success ? match.Groups[ProjectIdGroupIndex].Value : null;
        }

        private List<T> GetElementList<T>(string xpath) where T : IElement
        {
            return ElementFactory.FindElements<T>(By.XPath(xpath), "Список элементов").ToList();
        }
    }
}
