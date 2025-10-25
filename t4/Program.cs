using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList al = new ArrayList { 1, 2, 3, -10, 20, 55 };
            int pos = 0;
            foreach (int i in al)
            {
                if (i > 0)
                    ++pos;
            }
            Console.WriteLine($"{pos} положительных");
        }
    }
}
