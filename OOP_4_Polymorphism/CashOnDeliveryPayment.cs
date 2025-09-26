using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class CashOnDeliveryPayment: Payment
    {
        public string Address { get; set; }
        public CashOnDeliveryPayment(decimal amount, string address):base(amount)
        {
            Address = address;
        }
        public override bool Validate()
        {
            base.Validate();
            if (String.IsNullOrWhiteSpace(Address))
            {
                //Console.WriteLine("invalid Address");
                return false;
            }
            else
            {
                return true;
            }
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"cash ${Amount} will be collected on delivery to {Address}");
        }
    }
}
