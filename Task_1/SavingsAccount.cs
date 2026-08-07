using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1
{
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate {  get; set; }

        public void ApplyInterest()
        {
            decimal InterestAmount= _balance * InterestRate;
            Deposit(InterestAmount);
        }
        public override string GetAccountType()
        {
            return "savings";
        }
    }
}
