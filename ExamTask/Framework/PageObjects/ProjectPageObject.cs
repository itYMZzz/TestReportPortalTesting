using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Models;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class ProjectPageObject : Form
    {
        private readonly ILabel NoTestYetAlert = ElementFactory.GetLabel(
            By.XPath("//*[contains(@class, 'sr-only')]"), "No test yet alert");

        public ProjectPageObject() : base(
            By.XPath("//*[@data-target = '#addTest']"),
            "Project page")
        { }

        public List<TestModel> GetTestsFromTable()
        {
            NoTestYetAlert.State.WaitForNotDisplayed();

            var tests = new List<TestModel>();

            var table = ElementFactory.GetLabel(By.XPath("//*[@class = 'table']"), "Таблица тестов");
            //Сделать кастомный вейт
            AqualityServices.ConditionalWait.WaitFor(() =>
                table.State.IsDisplayed &&
                table.GetElement().FindElements(By.TagName("tr")).Count > 1);

            var rows = table.FindChildElements<ILabel>(By.TagName("tr"));

            for (int i = 1; i < rows.Count; i++) 
            {
                var rowElement = rows[i].GetElement();
                var elements = rowElement.FindElements(By.TagName("td"));

                if (elements.Count < 6)
                    continue;

                var test = new TestModel
                {
                    Name = elements[0].Text.Trim(),
                    Method = elements[1].Text.Trim(),
                    Status = elements[2].Text.Trim(),
                    StartTime = DateTime.Parse(elements[3].Text.Trim()),
                    EndTime = DateTime.TryParse(elements[4].Text.Trim(), out var d) ? d : null,
                    Duration = TimeSpan.TryParse(elements[5].Text?.Trim(), out var timeSpan) ? timeSpan : null

                };

                tests.Add(test);
            }

            return tests;
        }


        public void GoToTest(TestModel test)
        {
            var table = ElementFactory.GetLabel(By.XPath("//*[@class = 'table']"), "Таблица тестов");
            //Сделать кастомный вейт 
            //AqualityServices.ConditionalWait.WaitFor(() =>
            //table.State.IsDisplayed &&
            //table.GetElement().FindElements(By.TagName("tr")).Count > 1);

            var rows = table.FindChildElements<ILabel>(By.TagName("tr"));

            for (int i = 1; i < rows.Count; i++)
            {
                var rowElement = rows[i].GetElement();
                var cells = rowElement.FindElements(By.TagName("td"));

                if (cells.Count == 0)
                    continue;

                var link = cells[0].FindElement(By.TagName("a"));
                var testName = link.Text.Trim();

                if (string.Equals(testName.Trim(), test.Name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    link.Click();
                    return;
                }
            }
        }
    }
}
