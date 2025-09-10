using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public  class OutParamDemo
    {
        public static void Main(string[] args)
        {
            int c = 0;
            int d = 0;
            int e, f;
           OutParamDemo demo = new OutParamDemo();
            demo.Calculate(5, 7, ref c, ref d);
            demo.Calculate2(5,7, out e, out f);
            Console.WriteLine("value of c & d :- {0} and {1}", c, d);
            Console.WriteLine("value of e & f:- {0} and {1}",e, f);

        }
        public void Calculate(int a,int b,ref int c,ref int d) 
        {
            c = a + b;
            d = a * b;
        }
        public void Calculate2(int a,int b,out int c,out int d) 
        {
            c= a + b;
            d = a * b;
        }
    }
}
