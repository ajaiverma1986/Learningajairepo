using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class BuilderDPForSweet
    {
        public static void Main(string[] args)
        {
            var builder=new SweetBuilder().Sugar("5Kg").Milk("10 Liter").Gas("14.5 Kg").oil("2 liter").Build();
            Console.WriteLine(builder);
        }
    }
    public class Sweet
    {
        public string Sugar {  get; set; }
        public string Milk { get; set; }
        public string Gas { get; set; }
        public string oil { get; set; }
        public override string ToString()
        {
            
            return $"Sweets [Sugar={Sugar},Milk={Milk},Gas={Gas},Oil={oil}]";
        }
    }
    public class SweetBuilder
    {
        Sweet _sweet=new Sweet();
        public SweetBuilder Sugar(string sugar)
        {
            _sweet.Sugar = sugar ;
            return this ;
        }
        public SweetBuilder Milk(string milk)
        {
            _sweet.Milk = milk ;
            return this ;
        }
        public SweetBuilder Gas(string gs) {
            _sweet.Gas = gs ;
            return this ;
        }
        public SweetBuilder oil(string oil) {
            _sweet.oil = oil ;
            return this ;
        }
        public Sweet Build()
        {
            return _sweet ;
        }
    }
}
