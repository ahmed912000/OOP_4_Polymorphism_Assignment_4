using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class CreditCardPayment:Payment
    {
        public string CardNumber { get; set; }
        public CreditCardPayment(decimal amount, string cardnum): base(amount)
        {
            CardNumber = cardnum;
        }
        public override bool Validate()
        {
            base.Validate();
            if(String.IsNullOrWhiteSpace(CardNumber) || CardNumber.Length < 12)
            {
               // Console.WriteLine("invalid Card Number");
                return false;
            }
            return true;
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"charging ${Amount} to credit card number {CardNumber}");
        }

    }
}
