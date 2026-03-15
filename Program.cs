using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практична1_Зд7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Гамай");

            Console.Write("Введіть чотиризначне число: ");
            int number = int.Parse(Console.ReadLine());


            if (number < 1000 || number > 9999)
            {
                Console.WriteLine("Помилка! Будь ласка, введіть число від 1000 до 9999.");
                return;
            }


            int thousands = number / 1000;
            int hundreds = (number / 100) % 10;
            int tens = (number / 10) % 10;
            int units = number % 10;


            int sum = thousands + hundreds + tens + units;


            Console.WriteLine($"\nРезультати аналізу числа {number}:");
            Console.WriteLine($"Кількість сотень: {hundreds}");
            Console.WriteLine($"Кількість десятків: {tens}");
            Console.WriteLine($"Кількість одиниць: {units}");
            Console.WriteLine($"Сума всіх цифр: {sum}");
        }
    }
}
