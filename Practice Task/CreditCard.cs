using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    internal class CreditCard:PaymentMethod
    {
        public decimal CreditLimit {  get; set; }
        public CreditCard(decimal balance,decimal creditLimit) :base(balance)
        {
            CreditLimit = creditLimit;
        }

        public override bool Charge(decimal amount)
        {
            if(Balance - amount>= -CreditLimit)
            {
                Balance -= amount;
                return true;
            }
            return false;

        }
    }
}
