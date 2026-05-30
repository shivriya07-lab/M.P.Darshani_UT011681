using System;
using System.Collections.Generic;

namespace FullBankApplication
{
    internal class BankAccount : IAccount
    {
        public string AccountNumber { get; private set; }
        public string AccountHolder { get; private set; }
        public string Password { get; private set; }
        public double Balance { get; private set; }

        private List<Transaction> transactions = new List<Transaction>();

        public IReadOnlyList<Transaction> Transactions => transactions.AsReadOnly();

        public BankAccount(string accountNumber, string accountHolder, string password, double firstDeposit)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Password = password;
            Balance = firstDeposit;

            transactions.Add(new Transaction("Account Created", firstDeposit));
        }

        // DEPOSIT
        public void Deposit(double amount, string description)
        {
            if (amount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("❌ Invalid Deposit Amount");

                Console.ResetColor();
                return;
            }

            Balance += amount;

            transactions.Add(new Transaction(description, amount));

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("✅ Deposit Successful");

            Console.ResetColor();
        }

        // WITHDRAW
        public void Withdraw(double amount, string description)
        {
            if (amount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("❌ Invalid Amount");

                Console.ResetColor();
                return;
            }

            if (amount > Balance)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("❌ Insufficient Balance");

                Console.ResetColor();
                return;
            }

            Balance -= amount;

            transactions.Add(new Transaction(description, -amount));

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("✅ Withdraw Successful");

            Console.ResetColor();
        }

        // ACCOUNT INFO
        public void ShowAccountInfo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("===== ACCOUNT DETAILS =====");

            Console.WriteLine($"Holder : {AccountHolder}");

            Console.WriteLine($"Account No : {AccountNumber}");



            Console.WriteLine($"Balance : Rs.{Balance}");

            Console.ResetColor();
        }
    }
}
