using System;
//using Day29_Ecommerce_assignment2.Services;

namespace Day29_Ecommerce_assignment2.Services
{
    public class LoggingService : ILoggingService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {DateTime.Now}: {message}");
        }
    }
}
