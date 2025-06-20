using Aquality.Selenium.Browsers;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Text;

namespace Framework.CustomWrappers
{
    public class CustomAsserts
    {
        public static void That(bool actual, string? message)
        {
            AqualityServices.Logger.Info($"Проверяем что: {message}");

            try
            {
                Assert.That(actual, message);
                CustomLogger.Info($"Проверка прошла успешно: {message} =  {actual}");
            }
            catch (AssertionException ex)
            {
                CustomLogger.Error($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
                throw new AssertionException($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
            }
        }

        public static void ThatEquals(object actual, object expected, string message)
        {
            AqualityServices.Logger.Info($"Проверяем что: {message}");

            try
            {
                Assert.That(actual, Is.EqualTo(expected));
                CustomLogger.Info($"Проверка прошла успешно: {message} =  {actual}");
            }
            catch (AssertionException ex)
            {
                CustomLogger.Error($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
                throw new AssertionException($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
            }
        }
    }
}
