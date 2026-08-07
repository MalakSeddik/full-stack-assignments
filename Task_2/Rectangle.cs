using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Rectangle : Shape, IDrawable
    {
        public double Width {  get; set; }
        public double Height { get; set; }
        public override double Area()
        {
            return Width * Height;
        }
        public void Draw()
        {
            Console.WriteLine(" ----- ");
            Console.WriteLine("|     |");
            Console.WriteLine(" ----- ");
        }
       
    }
}
