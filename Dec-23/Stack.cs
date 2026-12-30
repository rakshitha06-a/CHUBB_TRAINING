
using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Stack<int> numbers = new Stack<int>();

        numbers.Push(10);
        numbers.Push(20);
        numbers.Push(30);
        numbers.Push(40);

        Console.WriteLine("Stack: " + string.Join(", ", numbers));

        Console.WriteLine("Peek: " + numbers.Peek());

        Console.WriteLine("After Peek: " + string.Join(", ", numbers));

        Console.WriteLine("Popped: " + numbers.Pop());

        Console.WriteLine("After Pop: " + string.Join(", ", numbers));

        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        Console.WriteLine("Count: " + numbers.Count);

    }
    //google---amazon---flipkart---stackoverflow---history object of browser
}
