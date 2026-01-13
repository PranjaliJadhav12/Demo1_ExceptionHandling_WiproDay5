using System;

namespace Demo1_ExceptionHandling
{
    // Business logic class
    class BankAccount
    {
        private decimal dailyLimit = 1000;             // daily transaction limit
        private decimal totalTransactionsToday = 0;    // total transactions done today

        public void MakeTransaction(decimal amount)
        {
            if (totalTransactionsToday + amount > dailyLimit)
            {
                // Throwing user-defined exception
                throw new DailyLimitExceededException("Daily transaction limit exceeded.");
            }

            totalTransactionsToday += amount;
            Console.WriteLine($"Transaction of {amount} completed successfully.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            try
            {
                account.MakeTransaction(400);
                account.MakeTransaction(300);
                account.MakeTransaction(500); // This will exceed limit
            }
            catch (DailyLimitExceededException ex)
            {
                Console.WriteLine("Exception caught: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction process completed.");
            }

            Console.ReadLine();
        }
    }
}