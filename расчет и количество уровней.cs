using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace расчет_и_количество_уровней
{
    internal class Program
    {
        static void Main(string[] args)
        {
            levels = new List<decimal>();

            WriteLine();

            string str = ReadLine("Введите количество уровней: ");

            countLevels = Convert.ToInt32(str);

            str = ReadLine("Задайте верхнюю цену: ");

            PriceUp = decimal.Parse(str);

            str = ReadLine("Введите шаг уровня: ");

            StepLevel = decimal.Parse(str);

            WriteLine();

            Console.ReadLine();
        }

        static List<decimal> levels;

        static decimal PriceUp;

        static int countLevels;
        
        static decimal StepLevel 
        {
            get
            {
                return stepLevel;
            }

            set
            {
                stepLevel = value;
                decimal priceLevel = PriceUp;

                for (int i = 0; i < countLevels; i++)
                {
                    levels.Add(priceLevel);

                    priceLevel -= stepLevel;
                }
            }
        }

        static decimal stepLevel;

        static void WriteLine()
        {
            Console.WriteLine("Количество уровней в списке: " + levels.Count.ToString());

            for (int i = 0; i < levels.Count; i++)
            {
                Console.WriteLine(levels[i]);
            }
        }

        static string ReadLine(string message) 
        {
            Console.WriteLine(message);

            return Console.ReadLine();
        }
    }
}
