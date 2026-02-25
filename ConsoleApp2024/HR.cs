using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2024
{
     public class HR : Employee, iReportable
 {
     public HR(string name, double salary, double overtime)
         : base(name, salary, overtime)
     {
     }

     public override double CalculateSalary()
     {
         return Salary + Overtime;
     }

     public Report CreateReport(string content)
     {
         return new Report(Name, content);
     }
 }
}
