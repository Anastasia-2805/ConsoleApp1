using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  Перевірка дня та місяця
            Console.Write("Введіть перше число (день): ");
            if (!int.TryParse(Console.ReadLine(), out int number1))
            {
                Console.WriteLine("Некоректне значення для дня.");
                return;
            }

            Console.Write("Введіть друге число (місяць): ");
            if (!int.TryParse(Console.ReadLine(), out int number2))
            {
                Console.WriteLine("Некоректне значення для місяця.");
                return;
            }

            bool isDay = number1 >= 1 && number1 <= 31;
            bool isMonth = number2 >= 1 && number2 <= 12;

            if (isDay && isMonth)
                Console.WriteLine("Числа можуть бути днем та місяцем.");
            else
                Console.WriteLine("Числа не можуть бути днем та місяцем.");

            Console.WriteLine();

            //  Отримати два перших знаки після коми
            Console.Write("Введіть дійсне число: ");
            double number = double.Parse(Console.ReadLine());

            string numStr = number.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            int dotIndex = numStr.IndexOf('.');
            if (dotIndex != -1 && numStr.Length > dotIndex + 2)
            {
                int firstDigit = numStr[dotIndex + 1] - '0';
                int secondDigit = numStr[dotIndex + 2] - '0';
                int sum = firstDigit + secondDigit;
                Console.WriteLine($"{number} -> {firstDigit}+{secondDigit}={sum}");
            }

            Console.WriteLine();

            //  Привітання залежно від години
            Console.Write("Введіть годину (0–23): ");
            int h = int.Parse(Console.ReadLine());

            if (h >= 5 && h < 12)
                Console.WriteLine("Доброго ранку!");
            else if (h >= 12 && h < 18)
                Console.WriteLine("Добрий день!");
            else if (h >= 18 && h < 22)
                Console.WriteLine("Добрий вечір!");
            else
                Console.WriteLine("Доброї ночі!");

            Console.WriteLine();

            //  Знайти max і min серед трьох чисел
            Console.WriteLine("Введіть три цілі числа:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());

            int max = Math.Max(a, Math.Max(b, c));
            int min = Math.Min(a, Math.Min(b, c));
            Console.WriteLine($"Максимальне: {max}, Мінімальне: {min}");

            Console.WriteLine();

            //  Площа прямокутника
            Console.Write("Введіть довжину прямокутника: ");
            double length = double.Parse(Console.ReadLine());
            Console.Write("Введіть ширину прямокутника: ");
            double width = double.Parse(Console.ReadLine());

            double area = length * width;
            Console.WriteLine($"Площа прямокутника = {area}");

            Console.WriteLine();

            //  Перевірка парності
            Console.Write("Введіть ціле число: ");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine("Число парне.");
            else
                Console.WriteLine("Число непарне.");

            Console.WriteLine();

            //  Переведення температури
            Console.Write("Введіть температуру у градусах Цельсія: ");
            double C = double.Parse(Console.ReadLine());

            double F = C * 9 / 5 + 32;
            Console.WriteLine($"{C}°C = {F}°F");

            Console.WriteLine();

            //  Сума перших n натуральних чисел
            Console.Write("Введіть n: ");
            int n = int.Parse(Console.ReadLine());

            int sumN = n * (n + 1) / 2;
            Console.WriteLine($"Сума перших {n} натуральних чисел = {sumN}");
        }
    }
}
