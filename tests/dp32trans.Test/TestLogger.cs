using dp32trans.Abstractions;

namespace dp32trans.Test
{
    internal class TestLogger : IDp32Logger
    {
        public static readonly TestLogger Instance = new TestLogger();

        private TestLogger() { }

        public void Info(string message)
        {
            Log("Info", message);
        }

        public void Warn(string message)
        {
            Log("Warn", message);
        }

        public void Error(string message)
        {
            Log("Error", message);
        }

        private void Log(string logLevel, string message)
        {
            Console.WriteLine($"[{logLevel}] {message}");
        }
        
    }
}
