using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2024
{
    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee(string name, double salary, double overtime)
            : base(name, salary, overtime)
        {
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime;
        }
    }
    internal class HR
    {
    }
}
