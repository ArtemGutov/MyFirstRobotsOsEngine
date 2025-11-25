using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string str;

            double a, b, c;

            str = Console.ReadLine();

            a = Convert.ToInt32(str);

            str = Console.ReadLine();

            b = Convert.ToInt32(str);

            str = Console.ReadLine();

            c = Convert.ToInt32(str);

            double result_sum = a + b + c;

            double result_pro = a * b * c;

            Console.WriteLine("Сумма введенных чисел: " + result_sum);

            Console.WriteLine("Произведение введенных чисел: " + result_pro);
        }
}
