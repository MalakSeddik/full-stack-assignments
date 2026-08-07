using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1
{
    public class BankAccount
    {
        protected decimal _balance;
        public decimal Balance
        {
            get
            {
                return _balance;
            }
        }
        public string Owner { get; set; }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("amount cant be in negative");
            }

            _balance += amount;
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("withdrawl cant be in neative");
            }
            if (amount > _balance)
            {
                throw new ArgumentException("balance is insufficient");
            }
            _balance =_balance - amount;

        }
        public virtual string GetAccountType()
        {
            return "standard";
        }
    }
}
