using System;

namespace DailyCodingPractice.Interface
{
    internal class AccountApp
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter Initial Savings Account Balance: ");
            double balance = ReadAmount();
            SavingsAccount savingsAccount = new SavingsAccount(balance);
            Console.WriteLine("Initial balance: " + savingsAccount.balance);

            Console.WriteLine("Choose the operation (1 = Deposit/2 = Withdraw): ");
            int choice = ReadChoice();

            if (choice == 1)
            {
                Console.WriteLine("Enter amount to Deposit: ");
                savingsAccount.Deposit(ReadAmount());
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter amount to Withdraw: ");
                savingsAccount.Withdraw(ReadAmount());
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }

            Console.WriteLine("Enter Initial Current Account Balance: ");
            balance = ReadAmount();
            CurrentAccount currentAccount = new CurrentAccount(balance);
            Console.WriteLine("Initial balance: " + currentAccount.balance);

            Console.WriteLine("Choose the operation (1 = Deposit/2 = Withdraw): ");
            choice = ReadChoice();

            if (choice == 1)
            {
                Console.WriteLine("Enter amount to Deposit: ");
                currentAccount.Deposit(ReadAmount());
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter amount to Withdraw: ");
                currentAccount.Withdraw(ReadAmount());
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
            }
        }

        private static double ReadAmount()
        {
            double amount;
            while (!double.TryParse(Console.ReadLine(), out amount) || amount < 0)
            {
                Console.WriteLine("Please enter a valid non-negative amount.");
            }

            return amount;
        }

        private static int ReadChoice()
        {
            int.TryParse(Console.ReadLine(), out int choice);
            return choice;
        }
    }

    abstract class Account
    {
        public double balance;

        public void Deposit(double amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Deposit amount cannot be negative!");
                return;
            }

            balance += amount;
            Console.WriteLine("Balance after deposit: " + balance);
        }

        public abstract void Withdraw(double amount);
    }

    class SavingsAccount : Account
    {
        private const double MinimumBalance = 1000;

        public SavingsAccount(double balance)
        {
            this.balance = balance;
            Console.WriteLine("Savings Account =>");
        }

        public override void Withdraw(double amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Withdrawal amount cannot be negative!");
            }
            else if (balance - amount >= MinimumBalance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn {amount} successfully!");
                Console.WriteLine($"Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient Amount!");
            }
        }
    }

    class CurrentAccount : Account
    {
        public CurrentAccount(double balance)
        {
            this.balance = balance;
            Console.WriteLine("Current Account =>");
        }

        public override void Withdraw(double amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Withdrawal amount cannot be negative!");
            }
            else if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn {amount} successfully!");
                Console.WriteLine($"Final Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Insufficient Amount!");
            }
        }
    }
}
