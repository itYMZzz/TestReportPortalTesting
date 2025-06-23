using Aquality.Selenium.Browsers;
using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.CustomWrappers;
using Framework.Models;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using OpenQA.Selenium;
using SkiaSharp;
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
            var randomLogString = TextManager.RandomString();

            CustomLogger.Info(newProjectName + "Project name");
            CustomLogger.Info(randomLogString + "Log string");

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

            //Пробуем отключить куки
            AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
            BrowserHandler.RefreshPage();

            //Убрать в ТД номер варианта
            CustomAsserts.That(homePageObject.GetVariantNum().Equals("2"), "Номер в футере соответствует номеру варианта");
            //Убрать в ТД
            var projectId = homePageObject.GetProjectId("Nexage");
            homePageObject.GoToProjectPage("Nexage");
            
            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница с тестами отображена");

            var options = new JsonSerializerOptions
            {
                Converters = 
                { 
                    //Можно будет убрать
                    new FlexibleDateTimeConverter()
                }
            };
            var jsonList = RPApiExec.GetTestsJsonByProjectId(projectId).Content;
            List<TestModel> testsApi = JsonSerializer.Deserialize<List<TestModel>>(jsonList, options);
            var testsOnPage = projectPageObject.GetTestsFromTable();

            //Переделать сортировку, чтобы в модель парсился сразу подходящий вариант
            CustomAsserts.That(TestModel.IsSortedDescendingByStartTime(testsOnPage), "Тесты отсортированы по убыванию даты");
            
            //Подумать как реализовать эту отдельную проверку регистра
            CustomAsserts.That(testsOnPage.All(testOnPage => testsApi.Any(testApi =>
                string.Equals(testOnPage.Method, testApi.Method, StringComparison.OrdinalIgnoreCase))), "Тесты на странице присутствуют в Api ответе");

            BrowserHandler.GoToPreviousPage();
            CustomAsserts.That(homePageObject.State.WaitForDisplayed(), "Главная страница отображена");

            //Здесь падает
            homePageObject.ClickOnAddProject();
            TabsManager.SwitchToLastTab();
            CustomAsserts.That(addProjectForm.State.WaitForDisplayed(), "Форма добавления проекта отображена");
            
            addProjectForm.SetProjectName(newProjectName);
            addProjectForm.SubmitForm();
            CustomAsserts.That(addProjectForm.IsAlertSuccessAppear(), "Появилось сообщение об успешном сохранении");

            //CustomAsserts.That(!addProjectForm.IsAlertSuccessAppear(), "Оповещения об успехе нет");
            TabsManager.CloseTab();
            TabsManager.SwitchToLastTab();
            //BrowserHandler.PressKey(Keys.Escape);
            CustomAsserts.That(addProjectForm.State.WaitForNotDisplayed(), "Форма регистрации закрыта");

            BrowserHandler.RefreshPage();
            //Переделать получение Id и переход на нужный проект
            var projects = homePageObject.GetProjects();
            CustomAsserts.That(projects.Any(project => project.ProjectName.Equals(newProjectName, StringComparison.OrdinalIgnoreCase)),
                "Проект появился на странице");

            //Новое добавляем

            homePageObject.GoToProjectPage(newProjectName);
            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница проекта отображена");

            var newTest = new TestModel()
            {
                Sid = Sid,
                ProjectName = newProjectName, //Здесь тоже будет newProjectName
                StartTime = StartTime.AddTicks(-(StartTime.Ticks % TimeSpan.TicksPerSecond)).ToLocalTime(),
                Name = TestContext.CurrentContext.Test.FullName,
                Method = TestContext.CurrentContext.Test.MethodName,
                Env = Environment.MachineName,
                Browser = SettingsManager.BrowserName
            };

            string logContent = TextManager.RandomString();
            var screenshot = AqualityServices.Browser.Driver.GetScreenshot();
            byte[] screenshotBytes = screenshot.AsByteArray;

            ////RPApiExec.AddTest(newTest);
            ////RPApiExec.AddTestLog(newTest.Id, logContent, false);
            ////RPApiExec.AddTestAttachment(newTest.Id, screenshotBytes, "image/png");

            RPApiExec.PostTestRecordWithLogAndAttachments(newTest, logContent, screenshotBytes);
            
            CustomAsserts.That(projectPageObject.GetTestsFromTable()
                .Any(pageTest => pageTest.Name.Equals(newTest.Name)), "Проверяем что тест появился на странице без обновления");

            projectPageObject.GoToTest(newTest);

            CustomAsserts.ThatEquals(logContent, testInfoPageObject.GetLogs(), "Логи равны");

            var actualTest = testInfoPageObject.GetTestModelInfo();

            actualTest.Sid = Sid;
            actualTest.Id = newTest.Id;
            //Assert.Multiple(() =>
            //{
            //    Assert.AreEqual(newTest.Id, actualTest.Id, "Id mismatch");
            //    Assert.AreEqual(newTest.Sid, actualTest.Sid, "Sid mismatch");
            //    Assert.AreEqual(newTest.ProjectName, actualTest.ProjectName, "ProjectName mismatch");
            //    Assert.AreEqual(newTest.Duration, actualTest.Duration, "Duration mismatch");
            //    Assert.AreEqual(newTest.Method, actualTest.Method, "Method mismatch");
            //    Assert.AreEqual(newTest.Name, actualTest.Name, "Name mismatch");
            //    Assert.AreEqual(newTest.Env, actualTest.Env, "Env mismatch");
            //    Assert.AreEqual(newTest.Browser, actualTest.Browser, "Browser mismatch");
            //    Assert.AreEqual(newTest.Status, actualTest.Status, "Status mismatch");

            //    // Для StartTime и EndTime — сравнение через Ticks для точности:
            //    Assert.AreEqual(newTest.StartTime.Ticks, actualTest.StartTime.Ticks, "StartTime mismatch (Ticks)");
            //    Assert.AreEqual(newTest.StartTime.Kind, actualTest.StartTime.Kind, "StartTime Kind mismatch");
            //});
            
            CustomAsserts.ThatEquals(actualTest, newTest, "Проверяем что модели тестов равны");

            using var screenshotStream = new SKMemoryStream(screenshotBytes);
            using var actualImage = SKBitmap.Decode(screenshotStream);



            byte[] imageBytes = Convert.FromBase64String(testInfoPageObject.GetImageElement());
            using var imageStream = new SKMemoryStream(imageBytes);
            using var expectedImage = SKBitmap.Decode(imageStream);

            CustomAsserts.That(AreImagesEqual(expectedImage, actualImage), "Сравниваем изображения");
            
            Console.WriteLine("Base64 expected = " + expectedImage.ToString());
            Console.WriteLine("Base64 actual = " + actualImage.ToString());

        }

        [Test]
        public void partTesting()
        {
            var homePageObject = new HomePageObject();
            var projectPageObject = new ProjectPageObject();
            var addProjectForm = new AddProjectForm();
            var testInfoPageObject = new TestInfoPageObject();

            var newProjectName = TextManager.RandomString();
            var randomLogString = TextManager.RandomString();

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

            //Пробуем отключить куки
            AqualityServices.Browser.Driver.Manage().Cookies.AddCookie(cookie);
            BrowserHandler.RefreshPage();

            //Убрать в ТД номер варианта
            CustomAsserts.That(homePageObject.GetVariantNum().Equals("2"), "Номер в футере соответствует номеру варианта");
            //Убрать в ТД
            var projectId = homePageObject.GetProjectId("Nexage");
            homePageObject.GoToProjectPage("Nexage");

            CustomAsserts.That(projectPageObject.State.WaitForDisplayed(), "Страница с тестами отображена");

            var options = new JsonSerializerOptions
            {
                Converters =
                { 
                    new FlexibleDateTimeConverter(),
                }
            };

            var jsonList = RPApiExec.GetTestsJsonByProjectId(projectId).Content;
            List<TestModel> testsApi = JsonSerializer.Deserialize<List<TestModel>>(jsonList, options);
            var testsOnPage = projectPageObject.GetTestsFromTable();

            //Переделать сортировку, чтобы в модель парсился сразу подходящий вариант
            CustomAsserts.That(TestModel.IsSortedDescendingByStartTime(testsOnPage), "Тесты отсортированы по убыванию даты");

        }
        bool AreImagesEqual(SKBitmap img1, SKBitmap img2)
        {
            if (img1.Width != img2.Width || img1.Height != img2.Height)
                return false;

            for (int y = 0; y < img1.Height; y++)
            {
                for (int x = 0; x < img1.Width; x++)
                {
                    if (img1.GetPixel(x, y) != img2.GetPixel(x, y))
                        return false;
                }
            }
            return true;
        }
    }
}
