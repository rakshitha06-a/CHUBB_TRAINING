using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class VechicleManagement
    {
        public string RegistrationNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }

        public void Accelerate(int value)
        {
            Speed = Speed + value;
            Console.WriteLine($"Speed after acceleration: {Speed}");
        }

        public void Brake(int value)
        {
            Speed = Speed - value;
            if (Speed < 0)
            {
                Speed = 0;
            }
            Console.WriteLine($"Speed after braking: {Speed}");
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"Registration Number: {RegistrationNumber}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Speed: {Speed}");
        }
    }
}
