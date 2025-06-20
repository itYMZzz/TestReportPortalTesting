using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Framework.Models;
using OpenQA.Selenium;

namespace Framework.PageObjects
{
    public class ProjectPageObject : Form
    {
        
        public ProjectPageObject() : base(
            By.XPath("//*[@data-target = '#addTest']"), 
            "Project page") { }

        public List<TestModel> GetTestsFromTable()
        {
            var tests = new List<TestModel>();

            var table = ElementFactory.GetLabel(By.XPath("//*[@class = 'table']"), "Таблица тестов");
            var rows = table.FindChildElements<ILabel>(By.TagName("tr"));

            for (int i = 1; i < rows.Count; i++)
            {
                var cells = rows[i].GetElement();
                var elements = cells.FindElements(By.TagName("td"));

                var test = new TestModel();

                test.Name = elements[0].Text.Trim();
                test.Method = elements[1].Text.Trim();
                test.Status = elements[2].Text.Trim();
                test.StartTime = elements[3].Text.Trim();
                test.EndTime = elements[4].Text.Trim();
                test.Duration = elements[5].Text.Trim();

                tests.Add(test);
            }

            return tests;
        }
    }
}
