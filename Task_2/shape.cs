using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public abstract class Shape
    {
        public abstract double Area();
        public void Describe()
        {
            Console.WriteLine(this.GetType().Name + " and its area is: "+ Area());
        }
    }
}
