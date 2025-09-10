using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class Ractangle
    {
        public virtual int height { get; set; }
        public virtual int width { get; set; }
        public int Area()
        {
            return height * width;
        }
    }
    public class Square : Ractangle
    {
        public override int height
        { get => base.height; set => base.height = value; }
        public override int width { get => base.width; set => base.width = value; }
    }
}
