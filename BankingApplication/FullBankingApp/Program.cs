using System;
using System.Text;

namespace FullBankApplication
{
    internal class Program
    {
        static List<IAccount> accounts = new List<IAccount>();
        static void Main(string[] args)
        {

            while (true)
            {
                ShowHeader();

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");

                Console.Write("Choose an Option : ");
                Console.ResetColor();

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine();
                        Register();
                        break;

                    case 2:
                        Console.WriteLine();
                        Login();
                        break;

                    case 3:
                        Console.WriteLine(" Thanks for using Our Bank application!!!  ");
                        return;

                    default:
                        Error("Invalid Choice");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }

        // HEADER
        static void ShowHeader()
        {


            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("       =============================================================================================================       ");
            Console.WriteLine("                                                    BANK OF TRUST  🏦                                                       ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("                                        • Secure   • Trusted    • Simple Banking                                           ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("        ============================================================================================================        ");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                                            You are Welcome to BANK OF TRUST App!!                                          ");
            Console.WriteLine();
            Console.ResetColor();

        }

        // REGISTER
        static void Register()
        {

            Console.Write("Enter Your Name : ");
            string name = Console.ReadLine();

            Console.Write("Password : ");
            string password = Console.ReadLine();

            Console.Write("Account Number : ");
            string accNo = Console.ReadLine();

            Console.Write("Initial Deposit : ");
            double deposit = Convert.ToDouble(Console.ReadLine());

            IAccount account = new BankAccount(accNo, name, password, deposit);

            accounts.Add(account);

            Success("Registration Successful");

        }

        // LOGIN
        static void Login()
        {
            Console.Write("Account Number : ");

            string accNo =
                Console.ReadLine();

            Console.Write("Password : ");

            string pass =
                Console.ReadLine();

            foreach (var acc in accounts)
            {
                BankAccount user = (BankAccount)acc;

                if (user.AccountNumber == accNo && user.Password == pass)
                {
                    Success("Login Successful");

                    UserMenu(user);
                    return;
                }
            }

            Error("Wrong Account or Password");
        }

        // USER MENU
        static void UserMenu(BankAccount user)
        {
            while (true)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.WriteLine("===== USER MENU =====");

                Console.WriteLine("1. View Account");

                Console.WriteLine("2. Deposit");

                Console.WriteLine("3. Withdraw");

                Console.WriteLine("4. Transaction History");

                Console.WriteLine("5. Logout");

                Console.Write("Choose : ");

                Console.ResetColor();

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        user.ShowAccountInfo();
                        break;

                    case 2:
                        Deposit(user);
                        break;

                    case 3:
                        Withdraw(user);
                        break;

                    case 4:
                        ShowHistory(user);
                        break;

                    case 5:
                        return;

                    default:
                        Error("Invalid Choice!");
                        break;
                }

                Console.ReadKey();
            }
        }

        // DEPOSIT
        static void Deposit(BankAccount user)
        {
            Console.Write("Amount : ");

            double amount = Convert.ToDouble(Console.ReadLine());

            Console.Write("Description : ");

            string desc = Console.ReadLine();

            user.Deposit(amount, desc);
        }

        // WITHDRAW
        static void Withdraw(
            BankAccount user)
        {
            Console.Write("Amount : ");

            double amount = Convert.ToDouble(Console.ReadLine());

            Console.Write("Description : ");

            string desc = Console.ReadLine();

            user.Withdraw(amount, desc);
        }

        // HISTORY
        static void ShowHistory(BankAccount user)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("===== HISTORY =====");

            foreach (var t in user.Transactions)
            {
                Console.WriteLine($"{t.Date} | {t.Description} | Rs.{t.Amount}");
            }

            Console.ResetColor();
        }

        // SUCCESS
        static void Success(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("✅ " + msg);

            Console.ResetColor();
        }

        // ERROR
        static void Error(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("❌ " + msg);

            Console.ResetColor();
        }
    }
}