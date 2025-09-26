namespace OOP_4_Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q5
            BaseClass b1 = new DerivedClass1();
            BaseClass b2 = new DerivedClass2();
            DerivedClass2 d2= new DerivedClass2();

            //dynamic binding
            // وقت الرن هيلاقي ان الابن عامل اوفرايد للميثود فهينادي علي بتاعت الابن
            b1.DisplayMessage(); // Message Derived Class 1
            //وقت الرن هيلاقي ان الابن مش عامل اوفرايد ف هينفذ بتاعت الاب
            b2.DisplayMessage(); // Message from BaseClass
            //هنا بقا الابن عامل هايد للميثود ف مش هينفذ بتاعت الاب
            //static binding
            d2.DisplayMessage(); // Message Derived Class 2

            //Part 3 Part3 - Demonstration 1
            User ahmed = new (1, "Ahmed Samir", "ahmeddsamirr77@gmail.com", "123", Guid.NewGuid());
            UserDTO usDto = ahmed.ToDTO();

            UserDTO samir = new(2,"Samir","ahmeddsamirr10@gmail.com");
            User us = samir.ToUser();
            Console.WriteLine(ahmed);
            Console.WriteLine(usDto);
            Console.WriteLine();
            Console.WriteLine(samir);
            Console.WriteLine(us);

            //part3 Payment

            Payment[] payment={
                new CreditCardPayment(100, "1234-5678-9012"),
                new CreditCardPayment(50, "123"),
                new PayPalPayment(75, "customer@example.com"),
                new PayPalPayment(20, "invalidEmail"),
                new CashOnDeliveryPayment(120, "123 Main Street"),
                new CashOnDeliveryPayment(90, "")
            };
            foreach(var p in payment)
            {
                Console.WriteLine("---- New Payment ----");
                if (p.Validate())
                {
                    p.ProcessPayment();
                }
                else
                {
                    Console.WriteLine("Payment failed validation");
                }
            }

            





        }
    }
}
