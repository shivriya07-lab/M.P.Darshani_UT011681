using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace FullBankApplication
{
    internal interface IAccount
    {
        //blueprint of All account types
        string AccountNumber { get; }
        string AccountHolder { get; }
        double Balance { get; }
        IReadOnlyList<Transaction> Transactions { get; }
        void Deposit(double amount, string description);

        void Withdraw(double amount, string description);

        void ShowAccountInfo();


    }
}
