namespace SmartHouse.Services
{
    public static class LoggingService
    {
        private static readonly bool ENABLE_LOGGING = false;

        public static void Log(string message, object? data = null)
        {
            if (ENABLE_LOGGING)
            {
                var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                var logMessage = $"[{timestamp}] {message}";
                
                if (data != null)
                {
                    logMessage += $" | Data: {System.Text.Json.JsonSerializer.Serialize(data)}";
                }
                
                System.Diagnostics.Debug.WriteLine(logMessage);
            }
        }
    }
}