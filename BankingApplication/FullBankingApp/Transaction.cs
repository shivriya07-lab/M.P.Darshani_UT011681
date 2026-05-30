using System;

namespace FullBankApplication
{
    internal class Transaction
    {
        public string Description { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }

        public Transaction(string description, double amount)
        {
            Description = description;
            Amount = amount;
            Date = DateTime.Now;
        }
    }
}
