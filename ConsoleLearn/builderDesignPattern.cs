using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class builderDesignPattern
    {
        public static void Main(string[] args)
        {
            var builder=new Carbuilder().Engine("v8").Wheels("MMMMM").Colors("White").Build();
            Console.WriteLine(builder);
        }
    }
    public class Car
    {
        public string engine { get; set; }
        public string Wheels { get; set; }
        public string Colors { get; set; }
        public override string ToString()
        {
            return $"Car[engine={engine},wheels={Wheels},Colors={Colors}]";
        }
    }
    public class Carbuilder
    {
        Car _car=new Car();
        public Carbuilder Engine(string engine)
        {
            _car.engine = engine;
            return this;
        }
        public Carbuilder Wheels(string wheels) 
        { 
            _car.Wheels = wheels;
            return this;
        }
        public Carbuilder Colors(string colors) 
        { 
            _car.Colors = colors;
            return this;
        }
        public Car Build() 
        { 
            return _car;
        }
    }
}
