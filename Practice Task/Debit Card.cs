using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    internal class Debit_Card : PaymentMethod
    {
        public Debit_Card(decimal balance) : base(balance)
        {
        }
    }

}
