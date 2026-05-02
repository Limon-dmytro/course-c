using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a,c,d;
            double b = 10;
            a = Math.Pow(b, 2);
            c = Math.Sqrt(b);
            d = Math.Cos(90 * Math.PI / 180);
            Console.WriteLine($"{a}, {c}, {d}");
        }
    }
}
