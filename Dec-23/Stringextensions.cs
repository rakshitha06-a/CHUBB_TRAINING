using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public static class Stringextensions
    {
        public static int WordCount(this string value)
        {
            return value.Split(' ',
                StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
