using System;
using System.Linq;

static class StringExtensions
{
    // Count words
    public static int WordCount(this string text)
    {
        return text.Split(
            new char[] { ' ' },
            StringSplitOptions.RemoveEmptyEntries
        ).Length;
    }

    // Reverse string
    public static string ReverseText(this string text)
    {
        return new string(text.Reverse().ToArray());
    }

    // Check palindrome
    public static bool IsPalindrome(this string text)
    {
        string reversed = text.ReverseText();

        return text.Equals(
            reversed,
            StringComparison.OrdinalIgnoreCase
        );
    }

    // Remove spaces
    public static string RemoveSpaces(this string text)
    {
        return text.Replace(" ", "");
    }
}

class Program
{
    static void Main()
    {
        string text = "Welcome to C Sharp";
        string word = "madam";

        Console.WriteLine("Original: " + text);

        Console.WriteLine("Word Count: " + text.WordCount());

        Console.WriteLine("Reverse: " + text.ReverseText());

        Console.WriteLine("Palindrome: " + word.IsPalindrome());

        Console.WriteLine("Without Spaces: " + text.RemoveSpaces());
    }
}