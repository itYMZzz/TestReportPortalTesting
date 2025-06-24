using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.CustomWrappers;
using Framework.Models;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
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
            var randomLogString = TextManager.RandomString();

            var token = RPApiExec.GetToken(TestDataReader.LoadTestData().Variant, ApiClient).Content.ToString();

            BrowserHandler.GoToUrl(AuthUrl);

            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");
            
            CookiesHandler.AddCookie(CookiesHandler.CreateTokenCookie(token));
            BrowserHandler.RefreshPage();

            CustomAsserts.ThatEquals(homePageObject.GetVariantNum(), TestDataReader.LoadTestData().Variant, "Номер в футере соответствует номеру варианта");

            var projectId = homePageObject.GetProjectId(TestDataReader.LoadTestData().TestProjectName);
            homePageObject.GoToProjectPage(TestDataReader.LoadTestData().TestProjectName);

            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница с тестами отображена");

            var jsonList = RPApiExec.GetTestsJsonByProjectId(projectId, ApiClient).Content;
            List<TestModel> testsApi = JsonSerializer.Deserialize<List<TestModel>>(jsonList, JsonOptionsFactory.CreateDefaultOptions());
            var testsOnPage = projectPageObject.GetTestsFromTable();

            Assert.Multiple(() =>
            {
                CustomAsserts.That(TestModel.IsSortedDescendingByStartTime(testsOnPage), "Тесты отсортированы по убыванию даты");
           
                CustomAsserts.That(testsOnPage.All(testOnPage => testsApi.Any(testApi =>
                    string.Equals(testOnPage.Name, testApi.Name, StringComparison.OrdinalIgnoreCase))), "Имена тестов соответствуют Api ответу");

                CustomAsserts.That(testsOnPage.All(testOnPage => testsApi.Any(testApi =>
                    string.Equals(testOnPage.Method, testApi.Method, StringComparison.OrdinalIgnoreCase))), "Названия методов соответствуют Api ответу");

                CustomAsserts.That(testsOnPage.All(testOnPage => testsApi.Any(testApi =>
                    testOnPage.StartTime == testApi.StartTime)), "Время начала соответствует Api ответу");
            });

            BrowserHandler.GoToPreviousPage();

            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");

            homePageObject.ClickOnAddProject();
            TabsHandler.SwitchToLastTab();

            CustomAsserts.That(addProjectForm.State.WaitForDisplayed(), "Форма добавления проекта отображена");
            
            addProjectForm.SetProjectName(newProjectName);
            addProjectForm.SubmitForm();

            CustomAsserts.That(addProjectForm.IsAlertSuccessAppear(), "Появилось сообщение об успешном сохранении");

            TabsHandler.CloseTab();
            TabsHandler.SwitchToLastTab();
            BrowserHandler.RefreshPage();
            var projects = homePageObject.GetProjects();

            CustomAsserts.That(projects.Any(project => project.ProjectName.Equals(newProjectName, StringComparison.OrdinalIgnoreCase)),
                "Проект появился на странице");

            homePageObject.GoToProjectPage(newProjectName);

            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница проекта отображена");
         
            var newTest = new TestModel()
            {
                Sid = Sid,
                ProjectName = newProjectName,
                StartTime = StartTime.AddTicks(-(StartTime.Ticks % TimeSpan.TicksPerSecond)).ToLocalTime(),
                Name = TestContext.CurrentContext.Test.FullName,
                Method = TestContext.CurrentContext.Test.MethodName,
                Env = Environment.MachineName,
                Browser = SettingsManager.BrowserName
            };

            string logContent = TextManager.RandomString();
            var screenshotBytes = BrowserHandler.GetPageScreenshot().AsByteArray;

            RPApiExec.PostTestRecordWithLogAndAttachments(newTest, logContent, screenshotBytes, ApiClient);
            
            CustomAsserts.That(projectPageObject.GetTestsFromTable()
                .Any(pageTest => pageTest.StartTime == newTest.StartTime), "Тест появился на странице без обновления");

            projectPageObject.GoToTest(newTest);

            Assert.Multiple(() =>
            {
                CustomAsserts.ThatEquals(logContent, testInfoPageObject.GetLogs(), "Логи равны");
            
                var actualTest = testInfoPageObject.GetTestModelInfo();
                actualTest.Sid = Sid;
                actualTest.Id = newTest.Id;

                CustomAsserts.ThatEquals(actualTest, newTest, "Модели тестов равны");

                using var actualImage = ImageManager.LoadBitmapFromBytes(screenshotBytes);
                var base64Image = testInfoPageObject.GetImageElement();
                using var expectedImage = ImageManager.LoadBitmapFromBase64(base64Image);

                CustomAsserts.That(ImageManager.AreImagesEqual(expectedImage, actualImage), "Изображения равны");
            });
        }        
    }
}
