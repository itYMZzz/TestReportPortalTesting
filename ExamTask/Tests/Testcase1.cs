using Framework.APIs.ReportingPortalApi;

namespace Tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Console.WriteLine(RPApiExec.GetToken().Content.ToString());
        }
    }
}