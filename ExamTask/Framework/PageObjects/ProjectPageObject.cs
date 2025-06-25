using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Constants;
using Framework.Models;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class ProjectPageObject : Form
    {
        private readonly ILabel NoTestYetAlert = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'sr-only')]"), "No test yet alert");

        private const string TableXPathLocator = "//*[@class ='table']";

        public ProjectPageObject() : base(
            By.XPath("//*[@data-target ='#addTest']"),
            "Project page") { }

        public List<TestModel> GetTestsFromTable(int expectedColumns = 6)
        {
            NoTestYetAlert.State.WaitForNotDisplayed();

            var tests = new List<TestModel>();
            var table = ElementFactory.GetLabel(By.XPath(TableXPathLocator), "Таблица тестов");
            
            AqualityServices.ConditionalWait.WaitFor(() =>
                table.State.IsDisplayed &&
                table.GetElement().FindElements(By.TagName(RPPageObjectsConstants.TableRowTag)).Count > 1);

            var rows = table.FindChildElements<ILabel>(By.TagName(RPPageObjectsConstants.TableRowTag));

            DateTime? ParseDateTime(string text) => DateTime.TryParse(text.Trim(), out var dateTime) ? dateTime : null;

            TimeSpan? ParseTimeSpan(string text) => TimeSpan.TryParse(text?.Trim(), out var timeSpan) ? timeSpan : null;

            for (int i = 1; i < rows.Count; i++)
            {
                var cells = rows[i].GetElement().FindElements(By.TagName(RPPageObjectsConstants.TableDataTag));
              
                var test = new TestModel
                {
                    Name = cells[0].Text.Trim(),
                    Method = cells[1].Text.Trim(),
                    Status = cells[2].Text.Trim().ToUpperInvariant(),
                    StartTime = DateTime.Parse(cells[3].Text.Trim()),
                    EndTime = ParseDateTime(cells[4].Text),
                    Duration = ParseTimeSpan(cells[5].Text)
                };

                tests.Add(test);
            }

            return tests;
        }

        public void GoToTest(TestModel test)
        {
            var table = ElementFactory.GetLabel(By.XPath(TableXPathLocator), "Таблица тестов");

            var rows = table.FindChildElements<ILabel>(By.TagName(RPPageObjectsConstants.TableRowTag));

            for (int i = 1; i < rows.Count; i++)
            {
                var rowElement = rows[i].GetElement();
                var cells = rowElement.FindElements(By.TagName(RPPageObjectsConstants.TableDataTag));
                var link = cells[0].FindElement(By.TagName(RPPageObjectsConstants.LinkTag));
                var testName = link.Text.Trim();

                if (string.Equals(testName, test.Name, StringComparison.OrdinalIgnoreCase))
                {
                    link.Click();

                    return;
                }
            }
        }
    }
}
