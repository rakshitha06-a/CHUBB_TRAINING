using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Vechicle
    {
        public string RegistrationNumber;
        public string Brand;
        public string Model;
        public int Speed;
        public void Accelerate(int value)
        {
            Speed = Speed + value;
        }

        public void Brake(int value)
        {
            Speed = Math.Max(0, Speed - value);
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Registration Number: " + RegistrationNumber);
            Console.WriteLine("Brand: " + Brand);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("Speed: " + Speed);
        }
    }
}
