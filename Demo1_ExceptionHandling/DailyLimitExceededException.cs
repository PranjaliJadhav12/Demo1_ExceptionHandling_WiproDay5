using System;

namespace Demo1_ExceptionHandling
{
    // Custom exception class
    public class DailyLimitExceededException : Exception
    {
        // Constructor
        public DailyLimitExceededException(string message)
            : base(message) // calling base Exception class constructor
        {
        }
    }
}