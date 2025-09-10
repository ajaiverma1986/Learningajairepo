using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLearn
{
    public class ProtoTypeDesignPattern2
    {
        public static void Main(string[] args)
        {
            var st = new StudentMaster()
            {
               StudentId = 1,
               Name = "AJAI Verma",
               gender="M",
               classe="2nd"
            };
            StudentMaster st2=st.CloneManager();
            st2.StudentId = 2;
            st2.Name = "Ramvir singh";
            StudentMaster st3= st2.CloneManager();
            st3.StudentId = 3;
            st3.Name = "Priyanka Gupta";
            st3.gender = "F";

            Console.WriteLine("Student 1 detail {0},{1},{2},{3}", st.StudentId, st.Name, st.gender, st.classe);
            Console.WriteLine("Student 2 detail {0},{1},{2},{3}", st2.StudentId, st2.Name, st2.gender, st2.classe);
            Console.WriteLine("Student 2 detail {0},{1},{2},{3}", st3.StudentId, st3.Name, st3.gender, st3.classe);

        }
    }
    public interface IManager<T> 
    { 
        T CloneManager();
    }
    public class StudentMaster : IManager<StudentMaster>
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string gender { get; set; }
        public string classe { get; set; }
        public StudentMaster CloneManager()
        {
           return (StudentMaster)MemberwiseClone();
        }
    }
}
