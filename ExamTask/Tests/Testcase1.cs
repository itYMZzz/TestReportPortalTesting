using Aquality.Selenium.Browsers;
using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.CustomWrappers;
using Framework.Models;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using OpenQA.Selenium;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using Tests.Bases;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void Test1()
        {
            var homePageObject = new HomePageObject();
            var projectPageObject = new ProjectPageObject();
            var addProjectForm = new AddProjectForm();
            var testInfoPageObject = new TestInfoPageObject();

            var newProjectName = TextManager.RandomString();

            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");

            var token = RPApiExec.GetToken().Content.ToString();

            //Убрать в менеджер кукисов
            var cookie = new Cookie(
                name: "token",               
                value: token,  
                domain: "localhost",             
                path: "/",                        
                expiry: DateTime.Now.AddDays(1)  
            );

            AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
            BrowserHandler.RefreshPage();

            //Убрать в ТД номер варианта
            CustomAsserts.That(homePageObject.GetVariantNum().Equals("2"), "Номер в футере соответствует номеру варианта");
            //Убрать в ТД
            var projectId = homePageObject.GetProjectId("Nexage");
            homePageObject.GoToProjectPage("Nexage");
            
            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница с тестами отображена");

            var jsonList = RPApiExec.GetTestsJsonByProjectId(projectId).Content;
            List<TestModel> testsApi = JsonSerializer.Deserialize<List<TestModel>>(jsonList);
            var testsOnPage = projectPageObject.GetTestsFromTable();

            //Переделать сортировку, чтобы в модель парсился сразу подходящий вариант
            CustomAsserts.That(TestModel.IsSortedDescending(testsOnPage), "Тесты отсортированы по убыванию даты");
            
            //Подумать как реализовать эту отдельную проверку регистра
            CustomAsserts.That(testsOnPage.All(testOnPage => testsApi.Any(testApi =>
                string.Equals(testOnPage.Method, testApi.Method, StringComparison.OrdinalIgnoreCase))), "Тесты на странице присутствуют в Api ответе");

            BrowserHandler.GoToPreviousPage();
            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");

            homePageObject.ClickOnAddProject();
            CustomAsserts.That(addProjectForm.State.WaitForDisplayed(), "Форма добавления проекта отображена");
            CustomAsserts.That(!addProjectForm.IsAlertSuccessAppear(), "Оповещения об успехе нет");
            
            addProjectForm.SetProjectName(newProjectName);
            addProjectForm.SubmitForm();
            CustomAsserts.That(addProjectForm.IsAlertSuccessAppear(), "Появилось сообщение об успешном сохранении");

            BrowserHandler.PressKey(Keys.Escape);
            CustomAsserts.That(addProjectForm.State.WaitForNotDisplayed(), "Форма регистрации закрыта");

            BrowserHandler.RefreshPage();
            //Переделать получение Id и переход на нужный проект
            var projects = homePageObject.GetProjects();
            CustomAsserts.That(projects.Any(project => project.ProjectName.Equals(newProjectName, StringComparison.OrdinalIgnoreCase)),
                "Проект появился на странице");

        }

        [Test]
        public void TestStep4()
        {
            var homePageObject = new HomePageObject();
            var projectPageObjects = new ProjectPageObject();
            var addProjectForm = new AddProjectForm();
            var testInfoPageObject = new TestInfoPageObject();

            var newProjectName = TextManager.RandomString();

            homePageObject.GoToProjectPage("7"); //Заглушка для тестов. Изменить на сгенерированный новый проект newProjectName

            CustomAsserts.That(projectPageObjects.State.WaitForDisplayed(), "Страница проекта отображена");

            var newTest = new TestModel()
            {
                Sid = Sid,
                ProjectName = "7", //Здесь тоже будет newProjectName
                StartTime = StartTime,
                Name = TestContext.CurrentContext.Test.FullName,
                Method = TestContext.CurrentContext.Test.MethodName,
                Env = Environment.MachineName,
                Browser = SettingsManager.BrowserName
            };
            //Убрать
            string baseDir = AppDomain.CurrentDomain.BaseDirectory; 
            string testsFolder = Path.Combine(baseDir, "..", "..", ".."); 
            testsFolder = Path.GetFullPath(testsFolder);

            string logFilePath = Path.Combine(testsFolder, "Log", "log.log");
            string logContent = File.ReadAllText(logFilePath, Encoding.UTF8);
            var screenshot = AqualityServices.Browser.Driver.GetScreenshot();
            byte[] screenshotBytes = screenshot.AsByteArray;
            RPApiExec.PostTestRecord(newTest,logContent, screenshotBytes);
            
            
            
            CustomAsserts.That(projectPageObjects.GetTestsFromTable()
                .Any(pageTest => pageTest.Name.Equals(newTest.Name)), "Проверяем что тест появился на странице без обновления");
            
            //Thread.Sleep(TimeSpan.FromSeconds(2));
            //BrowserHandler.RefreshPage();

            projectPageObjects.GoToTest(newTest);

            var firstLineA = testInfoPageObject.GetLogs().Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)[0];
            var firstLineB = logContent.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)[0];

            var prefixA = firstLineA.Substring(0, firstLineA.IndexOf("|INFO"));
            var prefixB = firstLineB.Substring(0, firstLineB.IndexOf("|INFO"));

            //Переделать везде на ThatEquals где это нужно
            CustomAsserts.ThatEquals(prefixA, prefixB, "Логи равны");
        }

        
    }
}
