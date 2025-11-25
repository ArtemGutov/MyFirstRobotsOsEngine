using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace калькулятор
{
    internal class Program
    {
        static void Main(string[] args)
        {
           while (true)
            {
                Console.Clear();
                double a, b;
                
                try
                {
                    Console.Write($"Введите число 1:\t ");
                    a = double.Parse(Console.ReadLine());

                    Console.Write("Введите число 2:\t ");
                    b = double.Parse(Console.ReadLine());
                    // iii
                }
                catch (Exception)
                {
                    Console.WriteLine("Ошибка при введении числа");
                    Console.ReadLine();
                    continue;
                }

                Console.WriteLine("Выберите операцию: '+', '-', '*', '/':");
                string znak = Console.ReadLine();
                

                switch (znak)
                {
                    case "+":
                        Console.WriteLine(a + b);
                        break;
                    case "-":
                        Console.WriteLine(a - b);
                        break;
                    case "*":
                        Console.WriteLine(a * b);
                        break;
                    case "/":
                        if (b == 0)
                            Console.WriteLine("На ноль делить нельзя");
                        else
                            Console.WriteLine(a / b);
                        break;
                    default:
                        Console.WriteLine("Введено недопустимое значение");
                        break;
                }

                Console.ReadLine();
            }
        }
    }
}
