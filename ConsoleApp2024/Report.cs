using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2024
{
    public class Report : IPrintable
    {
        public string CreatedBy { get; set; }
        public string Content { get; set; }

        public Report(string createdBy, string content)
        {
            CreatedBy = createdBy;
            Content = content;
        }

        public string GetDetails()
        {
            return $"Report By: {CreatedBy}\nContent: {Content}";
        }
    }
    
    
    }

