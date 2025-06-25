using Aquality.Selenium.Browsers;
using NUnit.Framework;

namespace Framework.CustomWrappers
{
    public static class CustomAsserts
    {
        public static void That(bool condition, string? message)
        {
            RunAssertion(() => Assert.That(condition, message), condition, message);
        }

        public static void ThatEquals(object actual, object expected, string message)
        {
            RunAssertion(() => Assert.That(actual, Is.EqualTo(expected)), actual, message);
        }

        public static void ThatOrderedDescendingBy<T>(IEnumerable<T> collection, string propertyName, string message)
        {
            RunAssertion(
                () => Assert.That(collection, Is.Ordered.Descending.By(propertyName)),
                collection,
                message
            );
        }

        public static void ThatSubsetOf<T>(IEnumerable<T> actualSubset, IEnumerable<T> expectedSuperset, string? message = null)
        {
            string assertMessage = message ?? "Проверяем, что коллекция является подмножеством ожидаемой";
            RunAssertion(
                () => Assert.That(actualSubset, Is.SubsetOf(expectedSuperset)),
                actualSubset,
                assertMessage
            );
        }

        private static void RunAssertion(Action assertionAction, object value, string? message)
        {
            AqualityServices.Logger.Info($"Проверяем что: {message}");

            try
            {
                assertionAction();
                CustomLogger.Info($"Проверка прошла успешно: {message} = {value}");
            }
            catch (AssertionException ex)
            {
                CustomLogger.LogAndThrow(new AssertionException($"Проверка провалилась: {message}. Ошибка: {ex.Message}"));
            }
        }
    }
}
