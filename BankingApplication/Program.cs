using BankingApplication;
using System;
using System.Security.Principal;
using System.Threading;
using System.Transactions;
using System.Xml.Linq;

namespace BankingApplication
{
    public class BankAccount
    {
        public string Bankname;
        public string AccountHolder;
        public string AccountNumber;
        public decimal Balance;


        public List<Transaction> Transactions = new List<Transaction>();

        public void deposit()
        {
            Console.WriteLine("Enter deposit amount Please: ");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            decimal Acbalance = Convert.ToDecimal(500000.00);
            decimal currentbalance = Acbalance + depositAmount;
            Console.WriteLine();
            Console.WriteLine("Your CurrentBalance is " + currentbalance + ".00");

            if (depositAmount > 0)
            {
                Console.WriteLine("Your DepositAmount is " + depositAmount);
            }
            else
            {
                Console.WriteLine("Please deposit valid amount...");
            }

        }
        public void withdrawal()
        {
            Console.Write("Enter amount to withdraw: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount <= Balance && amount > 0)
            {
                Balance -= amount;
                Console.WriteLine($"You are withdrawing: {amount:C2}");
                Console.WriteLine($"Your Current Balance is: {Balance:C2}");
            }
            else if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }

        }
        public bool withdrawal(decimal amount)
        {
            if (amount > 0 && amount < Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;

        }
        public void Showtransaction()
        {
            Console.WriteLine("=========== TRANSACTION HISTORY =========");
            Console.WriteLine();

            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet");
                return;
            }
        }

    }


    internal class Program
    {
        static string Bankname;
        static string AccountHolder;
        static string AccountNumber;
        static decimal Balance;
        static void Main(string[] args)
        {
            Console.Title = "BANK OF TRUST";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===========================");
            Console.WriteLine("    BANK OF TRUST- BOT    ");
            Console.WriteLine("===========================");
            Console.WriteLine();
            DisplayWelcome();
            Console.WriteLine();
            Console.ResetColor();
            Console.WriteLine("===== BANK MENU =====");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;

            BankAccount Ac = new BankAccount();
            Ac.Bankname = "BANK OF TRUST";
            Ac.AccountNumber = "78636745386585";
            Ac.AccountHolder = "M.Subashani";
            Ac.Balance =509789654785590.00m;
            
            Console.WriteLine($" {Ac.Bankname}");
            Console.WriteLine($"{ Ac.AccountNumber} ");
            Console.WriteLine($"{ Ac.AccountHolder}");
            Console.WriteLine($"{ Ac.Balance}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();

        string choice;


            do
            {
               
                Console.WriteLine("1. View Account");
                Console.WriteLine("2. Transaction Details");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Exit");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Choose an option: ");
                
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("View Account Details...");
                        Console.WriteLine("------------------------");
                        break;

                    case "2":
                        Console.WriteLine("Transaction Details....");
                        Ac.deposit();
                        Ac.withdrawal(1000);
                        Ac.Showtransaction();
                        Console.WriteLine("------------------------");
                        break;

                    case "3":
                        Ac.deposit();
                        Console.WriteLine("------------------------");
                        break;

                    case "4":
                        Ac.withdrawal(1000);
                        Console.WriteLine("------------------------");
                        break;

                    case "5":
                        Console.WriteLine("Thank you for using BANK OF TRUST!");
                        Console.WriteLine("Exiting program...");
                        Thread.Sleep(2000);
                        Console.WriteLine("------------------------");
                        break;
                    
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
               

            } while (choice != "5");
           







            /*Console.WriteLine("Enter deposit amount Please: ");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            decimal Acbalance = Convert.ToDecimal(500000.00);
            decimal currentbalance = Acbalance + depositAmount;
            Console.WriteLine();
            Console.WriteLine("Your CurrentBalance is " + currentbalance + ".00");
            */






            /*if (depositAmount > 0)
            {
                Console.WriteLine("Your DepositAmount is " + depositAmount);
            }
            else
            {
                Console.WriteLine("Please deposit valid amount...");
            }
            */
            /*
            Console.Write("Enter your choice: ");
             int choice = Convert.ToInt32(Console.ReadLine());
             if (choice == 1)
             {
                 Console.WriteLine("Viewing Account Details...");
             }
             else if (choice == 2)
             {
                 Console.WriteLine("Checking Balance...");
             }
             else if (choice == 3)
             {
                 Console.WriteLine("Deposit Money");
             }
             else if (choice == 4)
             {
                 Console.WriteLine("Withdraw Money");
             }
             else if (choice == 5)
             {
                 Console.WriteLine("Exiting...");
             }
             else {
                 Console.WriteLine("Invalid Choice...Please Try again..");
             }
            */
            /*string choice; 
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Viewing Account Details...");
                    break;

                case 2:
                    Console.WriteLine("Checking Balance...");
                    break;

                case 3:
                    Console.WriteLine("Deposit Money");
                    break;

                case 4:
                    Console.WriteLine("Withdraw Money");
                    break;

                case 5:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
            */

            /*
            string Bname = "BANK OF TRUST";
            Console.WriteLine("Bank Name : "+Bname);
            Console.WriteLine();
            string Acholder = "Suba";
            Console.WriteLine("Bank Account holder Name : " + Acholder);
            Console.WriteLine();
            int Acnum = 76548960;
            Console.WriteLine("Bank Account Numkber : " + Acnum);
            Console.WriteLine();
            decimal Acbal = 5000.9978m;
            Console.WriteLine("Bank Account Balance : " + Acbal);
            */

            /*
            Console.WriteLine("Enter Your Good Name Please?: ");
            string Uname = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("Welcome " + Uname + ",To Our Bank :)");
            */

            /*
             Console.Write("Enter Opening Balance? ");
             Console.WriteLine();
             decimal openingBalance = Convert.ToDecimal(Console.ReadLine());
             Console.WriteLine();
             Console.WriteLine($"Opening Balance: {openingBalance}");
            */

            //Bname = "BANK OF TRUST";
            //Console.WriteLine();
            //string Acholder = "Suba";
            //Console.WriteLine();
            //int Acnum = 76548960;
            //Console.WriteLine();
            //decimal Acbal = 5000.9978m;
            //Console.WriteLine($"Name: {Bname}");
            //Console.WriteLine($"Account No: {Acnum}");
            //Console.WriteLine($"Balance: {Acbal:F2}");



            Console.ReadKey();
        }
        static void DisplayWelcome()
        {

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Welcome to BANK OF TRUST!");
            Console.WriteLine("**************************");
            Console.WriteLine();
        }
        static void DisplayMenu()
        {
            
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Transaction DEtails");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");
            Console.WriteLine();
            
           
        }
        static void DisplayDetails()
       {
            Console.WriteLine($"Name{Bankname}");
            Console.WriteLine($"Account No:{AccountNumber}");
            Console.WriteLine($"Balance:{Balance}");
        }
        static void DepositMoney()
        {
            Console.WriteLine("Enter deposit amount Please: ");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            decimal Acbalance = Convert.ToDecimal(500000.00);
            decimal currentbalance = Acbalance + depositAmount;
            Console.WriteLine();
            Console.WriteLine("Your CurrentBalance is " + currentbalance + ".00");

            if (depositAmount > 0)
            {
                Console.WriteLine("Your DepositAmount is " + depositAmount);
            }
            else
            {
                Console.WriteLine("Please deposit valid amount...");
            }
        }
        static decimal WithdrawMoney(decimal balance)
        {
            Console.Write("Enter amount to withdraw: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (amount <= balance && amount > 0)
            {
                balance -= amount;
                Console.WriteLine($"You are withdrawing: {amount:C2}");
                Console.WriteLine($"Your Current Balance is: {balance:C2}");
            }
            else if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }

            return balance;
        }
    }
   
}
