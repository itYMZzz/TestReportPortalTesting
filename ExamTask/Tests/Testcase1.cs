using Aquality.Selenium.Browsers;
using Framework.APIs.ReportingPortalApi;
using Framework.Browser;
using Framework.CustomWrappers;
using Framework.Models;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using OpenQA.Selenium;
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
            var testsPageObjects = new TestsPageObject();
            var addProjectForm = new AddProjectForm();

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
            
            CustomAsserts.That(testsPageObjects.State.WaitForDisplayed(), "Страница с тестами отображена");

            var jsonList = RPApiExec.GetTestsJson(projectId).Content;
            List<TestModel> testsApi = JsonSerializer.Deserialize<List<TestModel>>(jsonList);
            var testsOnPage = testsPageObjects.GetTestsFromTable();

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
            var testsPageObjects = new TestsPageObject();
            var addProjectForm = new AddProjectForm();

            var newProjectName = TextManager.RandomString();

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
    }
}
