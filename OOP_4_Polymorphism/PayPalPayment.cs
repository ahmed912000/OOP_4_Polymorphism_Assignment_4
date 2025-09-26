using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class PayPalPayment:Payment
    {
        public string Email { get; set; }
        public PayPalPayment(decimal amount, string email):base(amount)
        {
            Email= email;
        }
        public override bool Validate()
        {
            base.Validate();
            if (Email.Contains('@'))
            {
                return true;
            }
            else
            {
               // Console.WriteLine("invalid Email");
                return false;
            }
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"processing ${Amount} via PayPal account {Email}");
        }
    }
}
