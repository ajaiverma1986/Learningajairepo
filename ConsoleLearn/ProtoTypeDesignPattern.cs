using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{

    //proto type design pattern used to create new object by cloning the new object
    public interface IProtoType<T>
    {
        T Clone();
    }
    public class Employee:IProtoType<Employee>
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public double Salary { get; set; }

        public Employee Clone()
        {
            return (Employee)MemberwiseClone();//shallow copy
        }
    }
    public class ProtoTypeDesignPatern
    {
        public static void Main(string[] args)
        {
            var employee = new Employee()
            {
                EmployeeId = 1,
                EmployeeName = "Test",
                Salary = 10000
            };
            Employee employee2 = employee.Clone();
            employee2.EmployeeId = 2;
            employee2.EmployeeName = "AJAI Verma";
            Console.WriteLine("employee 1 Detail {0} {1} {2}",employee.EmployeeId,employee.EmployeeName,employee.Salary);
            Console.WriteLine("employee 2 Detail {0} {1} {2}", employee2.EmployeeId, employee2.EmployeeName, employee2.Salary);
        }
    }
}
