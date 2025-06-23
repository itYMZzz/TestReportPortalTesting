namespace Framework.Constants
{
    public class RPApiConstants
    {
        public const string DateTimeFormatQuerryParamName = "yyyy/MM/dd H:mm:ss";
        public const string ImageContentTypeParamName = "image/png";
    }

    public class RPApiQuerryParamNames
    {
        public const string StartTime = "startTime";
        public const string EndTime = "endTime";
        public const string ProjectName = "projectName";
        public const string TestName = "testName";
        public const string MethodName = "methodName";
        public const string Env = "env";
        public const string Browser = "browser";
        public const string Duration = "duration";
        public const string Status = "status";
        public const string Sid = "SID";
        public const string TestId = "testId";
        public const string Content = "content";
        public const string IsExeption = "isExeption";
        public const string ProjectId = "projectId";
        public const string Variant = "variant";
    }

    public class RPApiEndpoints
    {
        public const string GetToken = "/token/get";
        public const string GetTestsJson = "/test/get/json";
        public const string AddTest = "/test/put";
        public const string AddAttachment = "/test/put/attachment";
        public const string AddLog = "/test/put/log";
    }
}
