// See https://aka.ms/new-console-template for more information

using System;

class Account
{
    // These are Fields (Encapsulation from OOP)
    private string accountNumber;
    private string owner;
    private double balance;

    // These are Constructors
    public Account(string accountNumber, string owner, double initialBalance)
    {
        this.accountNumber = accountNumber;
        this.owner = owner;
        this.balance = initialBalance;
    }

    // This part is Method to Deposit Money
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Successfully deposited ${amount}. New balance: ${balance}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
    }

    // This part is Method to Withdraw Money
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Successfully withdrew ${amount}. New balance: ${balance}");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
    }

    // This part is Method to Display Balance
    public void DisplayBalance()
    {
        Console.WriteLine($"\nAccount Summary:");
        Console.WriteLine($"Owner: {owner}");
        Console.WriteLine($"Account Number: {accountNumber}");
        Console.WriteLine($"Current Balance: ${balance}\n");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Simple Bank Account Manager\n");

        // Create a new account
        Console.Write("Enter Account Number: ");
        string accountNumber = Console.ReadLine();

        Console.Write("Enter Account Owner's Name: ");
        string owner = Console.ReadLine();

        Console.Write("Enter Initial Balance: $");
        double initialBalance = Convert.ToDouble(Console.ReadLine());

        // Create account object
        Account myAccount = new Account(accountNumber, owner, initialBalance);

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\nChoose an operation:");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Display Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount to deposit: $");
                    double depositAmount = Convert.ToDouble(Console.ReadLine());
                    myAccount.Deposit(depositAmount);
                    break;
                case 2:
                    Console.Write("Enter amount to withdraw: $");
                    double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                    myAccount.Withdraw(withdrawAmount);
                    break;
                case 3:
                    myAccount.DisplayBalance();
                    break;
                case 4:
                    exit = true;
                    Console.WriteLine("Thank you for using the Bank Account Manager!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select between 1-4.");
                    break;
            }
        }
    }
}



