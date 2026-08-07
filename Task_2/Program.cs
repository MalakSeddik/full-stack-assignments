using System;
namespace Task_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Shape[] Shapes = new Shape[3];
            Shapes[0] = new Circle { Radius = 5 };
            Shapes[1] = new Rectangle { Width = 3, Height = 5 };
            Shapes[2] = new Triangle { Base = 3, Height = 2 };

            foreach (Shape shape in Shapes)
            {
                shape.Describe();
                IDrawable drawable = (IDrawable)shape;
                drawable.Draw();
            }

        }
    }
}