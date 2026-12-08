using System;

namespace OOP
{
    public class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Get 
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Get public, set private
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Balance cannot be 0 or negative!");
                }
            }
        }

        // Constructor
        public BankAccount(string accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
                return;
            }
            Balance = Balance + amount;
            Console.WriteLine($"Deposited: {amount}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }
            if (amount >= Balance)
            {
                Console.WriteLine("Insufficient balance!");
                return;
            }
            Balance = Balance - amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
    }
}