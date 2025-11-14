using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public interface IPayment
    {
        void Pay(int amount);
        void GetPaymentInfo();
    }
}
