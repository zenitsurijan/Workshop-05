using System;

namespace workshop05.Task1
{
    public class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Constructor – pass account number and initial balance
        public BankAccount(string accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;

            if (initialBalance <= 0)
            {
                Console.WriteLine("Initial balance must be greater than 0. Setting to 1.");
                balance = 1;
            }
            else
            {
                balance = initialBalance;
            }
        }

        // AccountNumber: only get (no set)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Balance: public get, private set, no 0 or negative
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Balance cannot be 0 or negative. Value ignored.");
                }
                else
                {
                    balance = value;
                }
            }
        }

        // Deposit method
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
                return;
            }

            Balance = Balance + amount;
            Console.WriteLine($"Deposited: {amount}. New balance: {Balance}");
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
                return;
            }

            // Don’t allow making balance 0 or negative
            if (amount >= Balance)
            {
                Console.WriteLine("Not enough balance or balance would become 0. Withdrawal cancelled.");
                return;
            }

            Balance = Balance - amount;
            Console.WriteLine($"Withdrew: {amount}. New balance: {Balance}");
        }
    }
}
