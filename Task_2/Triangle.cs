using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Triangle : Shape, IDrawable
    {
        public double Base {  get; set; }
        public double Height { get; set; }
        public override double Area()
        {
            return 0.5 * Base * Height;
        }
        public void Draw()
        {
            Console.WriteLine(" * ");
            Console.WriteLine("* *");
            Console.WriteLine("***");
        }
    }
}
