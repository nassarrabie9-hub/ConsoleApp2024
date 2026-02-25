using System;
using System.Collections.Generic;
using ConsoleApp2024; 


namespace ConsoleApp2024
{
    class Program
    {
        static void Print(IPrintable printable)
        {
            Console.WriteLine("------------");
            Console.WriteLine(printable.GetDetails());
            Console.WriteLine("------------");
        }

        static void Main(string[] args)
        {
            List<Report> reports = new List<Report>();

            var full = new FullTimeEmployee ("nassar", 3400, 3000);
            var part = new PartTimeEmployee("Ali", 200, 90);
            var manager = new Manager("sika", 10000, 2500, 20000);
            var hr = new HR("Mona", 6000, 1200);

            reports.Add(manager.CreateReport("Monthly Performance"));
            reports.Add(hr.CreateReport("Attendance Report"));

            Print(full);
            Print(part);
            Print(manager);
            Print(hr);

            foreach (var report in reports)
            {
                Print(report);
            }
        }
    }
}