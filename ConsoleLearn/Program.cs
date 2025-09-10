using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class Program
    {
        static void Main(string[] args)
        {
            //this is parent class object 
            Ractangle rc = new Ractangle();
            rc.height=100; rc.width = 100;
            int ar=rc.Area();
            Console.WriteLine("Area has been Calculated {0}",ar);

            // this is liscov subsitution principle 
            Square square = new Square();
            square.height = 100;
            square.width = 100;
            int ar1 = square.Area();
            Console.WriteLine("Area has been calculated {0}", ar1);

            // this is liscov subsitution principle without changing parent class behaviour 
            Ractangle square1 = new Square();
            square1.height = 100;
            square1.width = 100;
            int ar2 = square1.Area();
            Console.WriteLine("Area has been calculated {0}", ar2);

            //Extention Method Example
            string name = "AJAI VERMA";
            Console.WriteLine("Total Character in a stroing:{0}", name.CharacterCount());

            //Even odd by extention method
            Console.WriteLine("Please Enter a number");
            int a = int.Parse(Console.ReadLine());
            bool ab=a.EvenOdd();
            if (ab==true)
            {
                Console.WriteLine("this given no is even number");
            }
            else
            {
                Console.WriteLine("this given no is odd number");
            }
           
        }
    }
   
}
