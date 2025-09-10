using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleLearn
{
    public class TupleTwo
    {

        public static void Main(string[] args) 
        {
            var emp1 = new EmployeeRequest()
            {
                Id = 1,
                Name="Ajai Verma"
            };
            var emp2 = new EmployeeRequest()
            {
                Id = 2,
                Name = "KShirod Rout"
            };
            TupleTwo tp=new TupleTwo();
            var obj3=tp.GetDetail(emp1,emp2);
            Console.WriteLine("first Employee Data {0},{1}",obj3.Item1.Id,obj3.Item1.Name);
            Console.WriteLine("Second Employee Data {0},{1}", obj3.Item2.Id, obj3.Item2.Name);
        }
        public (EmployeeResponse, EmployeeResponse) GetDetail(EmployeeRequest obj1, EmployeeRequest obj2)
        {
            EmployeeResponse obj=new EmployeeResponse ();
            EmployeeResponse obj4 = new EmployeeResponse ();
            obj.Id = obj1.Id;
            obj.Name = obj1.Name;
            obj4.Id = obj2.Id;
            obj4.Name = obj2.Name;

            return (obj, obj4);
        }
    }
    public class EmployeeRequest 
    { 
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class EmployeeResponse 
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
