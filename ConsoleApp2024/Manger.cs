using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2024
{
    public class Manager : Employee, iReportable
    {
        public double Bonus { get; set; }

        public Manager(string name, double salary, double overtime, double bonus)
            : base(name, salary, overtime)
        {
            Bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return Salary + Overtime + Bonus;
        }

        public Report CreateReport(string content)
        {
            return new Report(Name, content);
        }
    }
    internal class Manger
    {
    }
}
