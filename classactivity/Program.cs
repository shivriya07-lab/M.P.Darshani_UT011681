using System;
using System.Collections.Generic;

namespace LearnLists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount pri = new BankAccount();
            
            pri.AccountNumber = "798654320";
            pri.Balance = 1000.00m;

            pri.Deposit(5000.00m);
            pri.Deposit(1000.00m);
            pri.Withdraw(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Withdraw(4000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Withdraw(5000.00m);
            pri.Withdraw(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Deposit(1000.00m);
            pri.Withdraw(1000.00m);


            pri.PrintStatement();

            Console.ReadKey();
        }
    }

    public class BankAccount
    {
        public string AccountNumber;
        public decimal Balance;

        public List<Transaction> Transactions = new List<Transaction>();

        private int transactionId = 1;

        //  Deposit method
        public void Deposit(decimal amount)
        {
            Balance += amount;

            Transaction t = new Transaction
            {
                TransactionID = transactionId++,
                TransactionType = "Deposit",
                Amount = amount,
                BalanceAfter = Balance,
                Date = DateTime.Now
            };

            Transactions.Add(t);
        }

        // Withdraw method
        public void Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                Console.WriteLine("Invalid or insufficient balance!");
                return;
            }

            Balance -= amount;

            Transaction t = new Transaction
            {
                TransactionID = transactionId++,
                TransactionType = "Withdraw",
                Amount = amount,
                BalanceAfter = Balance,
                Date = DateTime.Now
            };

            Transactions.Add(t);
        }

        //  Print Statement
        public void PrintStatement()
        {
            Console.WriteLine("=========== TRANSACTION HISTORY =========");
            Console.WriteLine();

            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet");
                return;
            }

            foreach (var t in Transactions)
            {
                Console.WriteLine($"{t.TransactionID,-3} {t.TransactionType,-10}  Rs.{t.Amount,8}   Rs.{t.BalanceAfter,8}   {t.Date:dd-MM-yyyy    HH:mm:ss}");
            }
        }
    }

    // Transaction Class
    public class Transaction
    {
        public int TransactionID;
        public string TransactionType;
        public decimal Amount;
        public decimal BalanceAfter;
        public DateTime Date;
    }
}