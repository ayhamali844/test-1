using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 900;
             int b = 500;
              int c = 200, d = 300;
                Console.WriteLine($"the value of a before swap is = {a}");
                 Console.WriteLine($"the value of b before swap is = {b}");
                  Console.WriteLine($"the value of c before swap is = {c}");
                 Console.WriteLine($"the value of d before swap is = {d}");
                swap(ref a, ref b);
               swaap(ref c, ref d);
              Console.WriteLine($"the value of a aftare swap is = {a}");
             Console.WriteLine($"the value of b aftare swap is = {b}");
            Console.WriteLine($"the value of c aftare swap is = {c}");
           Console.WriteLine($"the value of d aftare swap is = {d}");
        }
        public static void swap(ref int x, ref int y)
        {
              int temp;
             temp = x;
             x = y;
              y = temp;
        }
        public static void swaap(ref int x, ref int y)
        {
             int temp;
            temp = x;
            x = y;
             y = temp;
        }
    }
}
