namespace BookMyDoctor.Utility.Logger
{
    public static class ErrorLogger
    {
        private static string _logFilePath = @"C:\BookMyDoctorLogs\errors.txt"; 
        private static readonly Lock _lock = new();

        public static void Initialize(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public static void LogError(Exception ex, string layerName, string className, string methodName)
        {
            try
            {
                var logMessage = $"""
                    -----------------------------------------------
                    Date       : {DateTime.Now:yyyy-MM-dd HH:mm:ss}
                    Layer      : {layerName}
                    Class      : {className}
                    Method     : {methodName}
                    Message    : {ex.Message}
                    StackTrace : {ex.StackTrace}
                    -----------------------------------------------

                    """;

                lock (_lock)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath)!);
                    File.AppendAllText(_logFilePath, logMessage);
                }
            }
            catch
            {
            }
        }
    }
}