using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class TuppleDemo
    {
        public static void Main() 
        {
            TuppleDemo obj = new TuppleDemo();
           var obj1= obj.Calculate(5, 9);
            Console.WriteLine("Value of Tuple are : {0} and {1}",obj1.Item1,obj1.Item2);

        }
        public (int,int) Calculate(int a, int b) 
        {
            int x,y;
            x = a + b;
            y = a * b;
            return (x, y);
        }
    }
}
