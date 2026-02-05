using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice10Testing
{
    class Program
    {
        internal static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Практическая работа №10");
            Console.WriteLine();
            Console.WriteLine("Вариант 22. Метод получает два целых числа и находит их наименьшее общее кратное.");
            Console.WriteLine(new string('-', 60));

            Console.Write("Введите первое целое число: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите второе целое число: ");
            int b = int.Parse(Console.ReadLine());

            int lcm = CalculateLCM(a, b);

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"НОК({a}, {b}) = {lcm}");
        }

        static int CalculateGCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        static int CalculateLCM(int a, int b)
        {
            if (a == 0 || b == 0) return 0;
            return Math.Abs(a / CalculateGCD(a, b) * b);
        }
    }
}
