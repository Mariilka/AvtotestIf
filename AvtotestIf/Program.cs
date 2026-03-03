//Дано трехзначное число. Не прибегая к использованию строки, выведите наибольшую из его цифр
using System;

namespace First
{
    public static class Logic
    {

        public static int FindMaxDigit(int number)
        {
                int a = number / 100;
                number %= 100;
                int b = number / 10;
                number %= 10;
                int c = number;
                int max;

                if (a >= b && a >= c)
                {
                    max = a;
                }
                else if (b >= a && b >= c)
                {
                    max = b;
                }
                else
                {
                    max = c;
                }

                return max;

        }
        
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите трёхзначное число");

            int c = Convert.ToInt32(Console.ReadLine());

            if (c > 99 && c < 1000)
            {
                int maxDigit = Logic.FindMaxDigit(c);
                Console.WriteLine($"Максимальное число: {maxDigit}");
            }
            else
            {
                Console.WriteLine("Неверный ввод. Введите трёхзначное число");
            }
        }
    }
}