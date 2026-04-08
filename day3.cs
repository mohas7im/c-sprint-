//using System;
//using System.Collections.Generic;

//class BankAccount
//{
//    private static int nextId = 1;
//    private static decimal interestRate;
//    public static List<BankAccount> AllAccounts { get; } = new List<BankAccount>();
//    public int AccountId { get; }
//    public string Owner { get; set; }
//    public decimal Balance { get; private set; }

//    public BankAccount(string owner, decimal initial)
//    {
//        AccountId = nextId++;
//        Owner = owner;
//        Balance = initial;

//        AllAccounts.Add(this);
//    }

//    public static void SetInterestRate(decimal rate)
//    {
//        _interestRate = rate;
//    }

//    public void Deposit(decimal amt)
//    {
//        if (amt <= 0)
//        {
//            throw new ArgumentException("Positive only");
//        }
//        Balance += amt;
//    }
//    public void ApplyInterest()
//    {
//        Balance += Balance * (interestRate / 100);
//    }
//    public static void ApplyInterestToAllAccounts()
//    {
//        foreach (var acc in AllAccounts)
//        {

//            acc.ApplyInterest();
//        }
//    }

//    public bool Withdraw(decimal amt)
//    {
//        if (amt > Balance)
//            return false;

//        Balance -= amt;
//        return true;
//    }

//    public bool Transfer(BankAccount target, decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Transfer amount must be positive.");
//            return false;
//        }
//        if (amount > Balance)
//        {
//            Console.WriteLine("Insufficient funds for transfer.");
//            return false;
//        }

//        Withdraw(amount);
//        target.Deposit(amount);

//        Console.WriteLine($"Transferred {amount:C2} from {Owner} to {target.Owner}.");
//        return true;
//    }
//    public static void PrintAllAccounts()
//    {
//        Console.WriteLine("All Bank Accounts:");

//        foreach (var acc in AllAccounts)
//        {
//            Console.WriteLine($"ID:{acc.AccountId}, Owner:{acc.Owner}, Balance:{acc.Balance:C}");
//        }
//    }
//}

//class Oop
//{
//    public static void Main()
//    {
//        BankAccount acc1 = new BankAccount("John", 1000);
//        BankAccount acc2 = new BankAccount("Alice", 2000);
//        BankAccount acc3 = new BankAccount("Samual", 5000);

//        acc1.Deposit(500);
//        acc2.Withdraw(200);
//        acc3.Deposit(300);
//        acc3.Withdraw(100);

//        Console.WriteLine($"ID: {acc1.AccountId}, Owner: {acc1.Owner}, Balance: {acc1.Balance}");
//        Console.WriteLine($"ID: {acc2.AccountId}, Owner: {acc2.Owner}, Balance: {acc2.Balance}");
//        Console.WriteLine($"ID: {acc3.AccountId}, Owner: {acc3.Owner}, Balance: {acc3.Balance}");

//        acc1.Transfer(acc2, 200);

//        Console.WriteLine("enter name.");
//        string name = Console.ReadLine();

//        Console.WriteLine("enter amount.");
//        int initial_balance = int.Parse(Console.ReadLine());

//        BankAccount acc = new BankAccount(name, initial_balance);

//        BankAccount.SetInterestRate(5);
//        BankAccount.ApplyInterestToAllAccounts();
//        BankAccount.PrintAllAccounts();


//    }
//}