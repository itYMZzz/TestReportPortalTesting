namespace Framework.Utils
{
    public static class TimeInfoParser
    {
        private static readonly char[] LineSeparators = ['\r', '\n'];

        private const char DurationSeparator = ':';
        
        private const int ExpectedPartsCount = 2;
        private const int ValuePartIndex = 1;

        private const string TimeSpanFormat = @"hh\:mm\:ss\.fff";

        public static (DateTime startTime, DateTime? endTime, TimeSpan? duration) ParseTimeInfo(
            string startTimeRowName,
            string endTimeRowName,
            string durationRowName,
            string input)
        {
            DateTime startTime = DateTime.Now;
            DateTime? endTime = null;
            TimeSpan? duration = null;

            var lines = input.Split(LineSeparators, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                TryParseDateTimeLine(line, startTimeRowName, dateTime =>
                {
                    startTime = dateTime.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(dateTime, DateTimeKind.Local)
                        : dateTime.ToLocalTime();
                });

                TryParseDateTimeLine(line, endTimeRowName, dateTime =>
                {
                    endTime = dateTime;
                });

                TryParseDurationLine(line, durationRowName, timeSpan =>
                {
                    duration = timeSpan;
                });
            }

            return (startTime, endTime, duration);
        }

        public static void TryParseDateTimeLine(string line, string prefix, Action<DateTime> assignAction)
        {
            if (line.StartsWith(prefix))
            {
                var value = line.Substring(prefix.Length).Trim();

                if (!string.IsNullOrEmpty(value) && DateTime.TryParse(value, out var dateTime))
                {
                    assignAction(dateTime);
                }
            }
        }

        public static void TryParseDurationLine(string line, string prefix, Action<TimeSpan> assignAction)
        {
            if (line.StartsWith(prefix))
            {
                var parts = line.Split(DurationSeparator, ExpectedPartsCount);

                if (parts.Length == ExpectedPartsCount)
                {
                    var durationStr = parts[ValuePartIndex].Trim();

                    if (!string.IsNullOrEmpty(durationStr) &&
                        TimeSpan.TryParseExact(durationStr, TimeSpanFormat, null, out var timeSpan))
                    {
                        assignAction(timeSpan);
                    }
                }
            }
        }
    }
}
