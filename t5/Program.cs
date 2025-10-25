using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;
            do
            {
                Console.WriteLine("введите число (>0 для выхода)");
                x = int.Parse(Console.ReadLine());

            } while (x <= 0);
        }
    }
}
