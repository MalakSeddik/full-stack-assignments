using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Task_2
{
    public class Circle : Shape, IDrawable
    {
        public double Radius {  get; set; }
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }
        public void Draw()
        {
            Console.WriteLine("  ***  ");
            Console.WriteLine("*     *");
            Console.WriteLine("*     *");
            Console.WriteLine("  ***  ");
        }
      
    }
}
