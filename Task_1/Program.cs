using System;
namespace Task_1
{
    public class Program
    {
        static void Main(string[] args)
        {
            BankAccount account1 = new BankAccount();
            account1.Owner = "Malak";
            account1.Deposit(1000);

            SavingsAccount account2 = new SavingsAccount();
            account2.Owner = "Mariam";
            account2.Deposit(2000);
            account2.InterestRate = 0.1m;

            BankAccount[] accounts = new BankAccount[2];
            accounts[0] = account1;
            accounts[1] = account2;

            foreach(BankAccount account in accounts)
            {
                Console.WriteLine(account.GetAccountType() + "; Balance is: " + account.Balance);
            }

            // The line below would not work if uncommented,because Balance only has a "get" and no "set"; however you can only add money using .deposit() :)
            // account1.Balance = 5000;
        }
    }
}