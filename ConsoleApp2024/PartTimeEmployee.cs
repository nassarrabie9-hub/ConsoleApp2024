using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2024
{
    public class PartTimeEmployee : Employee
    {
        public double HourRate { get; set; }
        public double Hours { get; set; }

        public PartTimeEmployee(string name, double hourRate, double hours)
            : base(name, 0, 0)
        {
            HourRate = hourRate;
            Hours = hours;
        }

        public override double CalculateSalary()
        {
            return HourRate * Hours;
        }
    }
   
    
    }

