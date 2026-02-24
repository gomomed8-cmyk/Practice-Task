using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    abstract class PaymentMethod
    {
        public decimal Balance { get; protected set; }
        protected PaymentMethod(decimal balance) 
        {
            Balance = balance;
        }
        public virtual bool Charge(decimal amount)
        {
            if(Balance>=amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        

    }
}
