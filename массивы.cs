using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Урок_массивы_первые_шаги
{
    internal class массивы
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество элементов массива:\t ");

            int elementsCount = int.Parse(Console.ReadLine());

            int[] firstArray = new int[elementsCount];

            for (int i = 0; i < firstArray.Length; i++)
            {
                Console.Write($"\nВведите элемент массива под индексом {i}:\t ");
                firstArray[i] = int.Parse(Console.ReadLine());
            }
            
            Console.WriteLine("\nВывод массива: \t");

            for (int i = 0; i < firstArray.Length; i++)
            {
                Console.WriteLine(firstArray[i]);
            }

            Console.WriteLine("\nВывод массива в обратном порядке: \t");

            for (int i = firstArray.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(firstArray[i]);
            }

            int summa_elements_firstArray = 0;
            for (int i = 0; i < firstArray.Length; i++)
            {
                if (firstArray[i] % 2 == 0)
                    summa_elements_firstArray += firstArray[i];
            }
            Console.WriteLine("\nСумма четных чисел в массиве равна:\t" + summa_elements_firstArray);


            int minimal_Digit = firstArray[0];
            for (int i = 1; i < firstArray.Length; i++)
            {
                if (firstArray[i] < minimal_Digit)
                    minimal_Digit = firstArray[i];
            }
            Console.WriteLine("\nМинимальное число в массиве:\t" + minimal_Digit);
            Console.ReadLine();


        }
    }
}
