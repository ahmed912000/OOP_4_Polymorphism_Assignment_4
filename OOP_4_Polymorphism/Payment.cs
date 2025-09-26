
namespace OOP_4_Polymorphism
{
    internal class Payment
    {
        public decimal Amount { get; set; }

        public Payment(decimal amount)
        {
            
                Amount = amount;
            
        }
        public virtual bool Validate()
        {
            if(Amount > 0)
            {
                return true;
            }
            else
            {
                //Console.WriteLine("invalid amount");
                return false;
            }
        }

        public virtual void ProcessPayment()
        {
            Console.WriteLine("payment is processing");
        }
    }
}
