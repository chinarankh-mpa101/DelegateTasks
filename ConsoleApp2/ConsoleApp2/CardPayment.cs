using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class CardPayment:IPayment
    {
        public int Amount;
       
        
        public void GetPaymentInfo()
        {
            Console.WriteLine($"Payment info: {Amount}");
        }

        public void Pay(int amount)
        {
           Amount += amount;
            
        }
    }

    public class CashPayment : IPayment
    {
        public int Amount;
        public void GetPaymentInfo()
        {
            Console.WriteLine($"Cash Payment info: {Amount}");
        }

        public void Pay(int amount)
        {
            Amount += amount;
        }
    }
}
