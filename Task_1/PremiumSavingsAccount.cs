using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1
{
    public class PremiumSavingsAccount : SavingsAccount
    {
        public new void ApplyInterest()
        {
            InterestRate = InterestRate * 2;
            decimal InterestAmount = _balance * InterestRate;
            Deposit(InterestAmount);
        }
        public override string GetAccountType()
        {
            return "Premium Savings";
        }
        
    }
}
