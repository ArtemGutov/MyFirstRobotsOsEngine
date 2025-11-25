using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * Программа, вычисляющая среднее арифметическое 2 чисел
 */

namespace MyConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double first_digit, second_digit;

            Console.WriteLine("Вводим первое число:");

            first_digit = double.Parse(Console.ReadLine());

            Console.WriteLine("Вводим второе число:");

            second_digit = double.Parse(Console.ReadLine());

            double result = (first_digit + second_digit) / 2;

            Console.WriteLine("Среднее арифметическое введенных чисел: " + result);
            // new comment
        }
    }
}
