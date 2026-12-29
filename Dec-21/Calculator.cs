using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public int a { get; set; }
        public int b { get; set; }
        public void DisplayDetails()
        {
            Console.WriteLine($"Addition:{a+b}");
            Console.WriteLine($"Subtraction:{a-b}");
            Console.WriteLine($"Multiplication:{a*b}");
            Console.WriteLine($"Division:{a/b}");

        }
    }
}
