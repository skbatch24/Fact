using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fact
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int num = int.Parse(Console.ReadLine());
            int factorial = 1;
            for (int i = num; i >= 1; i--)
            {
                factorial = factorial * i;
            }
            Console.WriteLine("Factorial of {0} is {1} ", num, factorial);
        }
    }
}
