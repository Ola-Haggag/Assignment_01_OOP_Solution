using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP
{
    internal class Employee
    {
        public string Name;     
        private double Salary;

        public void SetSalary(double sa)
        {
            Salary = sa;
        }
        public void ShowInfo()
        {
            Console.WriteLine("Name" + Name + "," + "Salary" + Salary );
        }
    }
}
