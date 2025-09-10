using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public static class ExtentionMethod
    {
        public static int CharacterCount(this string srr)
        {
            return srr.Length;
        }
        public static bool EvenOdd(this int a)
        {
            if (a % 2 == 0)
            {
                return true;
            }
            else { 
                return false;
            }
        }
    }
}
