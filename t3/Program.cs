using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("n? ");
            int n = int.Parse(Console.ReadLine());

            bool isPrime = true;
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                Console.WriteLine($"{n} - простое число");
            } else {
                Console.WriteLine($"{n} - составное число");
            }
        }
    }
}
