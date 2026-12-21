using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Library
    {
        public int BookId;
        public string Title;
        public string Author;
        public bool IsAvailable;

        public void BorrowBook()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine(Title + " borrowed successfully");
            }
            else
            {
                Console.WriteLine(Title + " is not available");
            }
        }

        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine(Title + " returned successfully");
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Book ID: " + BookId);
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("Available: " + IsAvailable);
        }
    }
}
