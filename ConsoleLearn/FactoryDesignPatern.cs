using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public static class FactoryDesignPatern
    {
        public static void Main(string[] args)
        {
            Ishape ishape = ShapeFactory.Getshape("Circle");
            ishape.draw();
            Ishape isp2 = ShapeFactory.Getshape("Rectangle");
            isp2.draw();


        }
    }
    public interface Ishape
    {
       void draw();
    }
    public class Circle : Ishape
    {
        public void draw()
        {
            Console.WriteLine("Draw a circle");
        }
    }
    public class Rectangle : Ishape
    {
        public void draw()
        {
            Console.WriteLine("Draw a Rectangle");
        }
    }
    public static class ShapeFactory
    {
        public static Ishape Getshape(string shapeName)
        {
            switch (shapeName) 
            {
                case "Circle":
                    return new Circle();
                case "Rectangle":
                    return new Rectangle();
                default:
                     throw new  ArgumentException("shape not found");

            }
        }
    }
}
