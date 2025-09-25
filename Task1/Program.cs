using System;

namespace Task1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Введіть число:");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                string message = GetMessage(number);
                Console.WriteLine(message);
            }
            else
            {
                Console.WriteLine("Некоректне число!");
            }
        }

        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        public static string GetMessage(int number)
        {
            if (IsEven(number))
            {
                return "Двері відкриваються!";
            }
            else
            {
                return "Двері зачинені...";
            }
        }
    }
}