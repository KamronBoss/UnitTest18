using System;

namespace sadikov18
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Вариант 7: тестовый запуск функции F");

            double result = Variant7.Calculate(2, 3, 4, 5);
            Console.WriteLine($"Результат: {result}");
        }
    }

    public class Variant7
    {
        public static double Calculate(double a, double b, double c, double x)
        {
            if (x == 5 && c > 0) // вместо (x < 5 && c != 0) стало (x == 5 && c  > 0)
            {
                return -a * x * x - b;
            }
            else if (x == 100 && c == 0) // было (x > 5 && c == 0) стало (x > 100 && c == 0)
            {
                if (x == 0)
                    throw new DivideByZeroException("Знаменатель равен нулю (x=0).");

                return (x + a) / x;
            }
            else
            {
                if (c == 0)
                    throw new DivideByZeroException("Знаменатель равен нулю (c=0).");

                return -x + c; //было -x / c стало -x + c
            }
        }
    }
}
