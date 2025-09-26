using System.Threading.Channels;

namespace OOP_4_Polymorphism
{
    internal class Employee
    {
        public virtual void Print() => Console.WriteLine("Employee is working");
    }
    internal class Manager : Employee
    {
        public override void Print()
        {
            base.Print();
            Console.WriteLine("Manager is managing");
        }
    }
}
