using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double f = 100;
            double e = 10;
            double d = 20;

            Class1 conv = new Class1();

            double fe = conv.FtoE(f);
            double fd = conv.FtoD(f);

            double ef = conv.EtoF(e);
            double ed = conv.EtoD(e);

            double df = conv.DtoF(d);
            double de = conv.DtoE(d);


            Console.WriteLine($"{f}Ft = {fe} Euro");
            Console.WriteLine($"{f}Ft = {fd} Dollár");

            Console.WriteLine($"{e}Euro = {ef:n2} Forint");
            Console.WriteLine($"{e}Euro = {ed:n2} Dollár");

            Console.WriteLine($"{d}Dollar = {df} Forint");
            Console.WriteLine($"{d}Dollar = {de} Euro");





            Console.ReadKey();
        }
    }
}
