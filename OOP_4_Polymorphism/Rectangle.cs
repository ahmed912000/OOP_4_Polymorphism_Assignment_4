using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class Rectangle
    {
        public int Width {  get; set; }
        public int Height { get; set; }
        public Rectangle()
        {
            Width = 0;
            Height =0;
        }

        public Rectangle(int w, int h)
        {
            Width = w;
            Height = h;
        }
        public Rectangle(int wh)
        {
            Width = Height = wh;
        }
    }
}
