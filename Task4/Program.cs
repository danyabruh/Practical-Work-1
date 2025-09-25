using System;

namespace Task4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Введіть довжини сторін трикутника:");

            Console.Write("Сторона a: ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Некоректне значення для сторони a");
                return;
            }

            Console.Write("Сторона b: ");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Некоректне значення для сторони b");
                return;
            }

            Console.Write("Сторона c: ");
            if (!double.TryParse(Console.ReadLine(), out double c))
            {
                Console.WriteLine("Некоректне значення для сторони c");
                return;
            }

            // Перевірка на додатні числа
            if (a <= 0 || b <= 0 || c <= 0)
            {
                Console.WriteLine("Усі сторони мають бути додатними числами!");
                return;
            }

            if (!IsValidTriangle(a, b, c))
            {
                Console.WriteLine("Трикутник з такими сторонами не може існувати!");
                return;
            }

            Console.WriteLine($"Периметр: {GetPerimeter(a, b, c):F2}");
            Console.WriteLine($"Площа: {GetArea(a, b, c):F2}");
            Console.WriteLine($"Тип трикутника: {GetTriangleType(a, b, c)}");
        }

        public static bool IsValidTriangle(double a, double b, double c)
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        public static double GetPerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        public static double GetArea(double a, double b, double c)
        {
            // Формула Герона
            double s = GetPerimeter(a, b, c) / 2; // напівпериметр
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }

        public static string GetTriangleType(double a, double b, double c)
        {
            const double tolerance = 1e-9; // для порівняння дробових чисел

            // Сортуємо сторони для зручності
            double[] sides = { a, b, c };
            Array.Sort(sides);
            double side1 = sides[0];
            double side2 = sides[1];
            double side3 = sides[2]; // найбільша сторона

            // Перевірка на рівносторонній
            if (Math.Abs(a - b) < tolerance && Math.Abs(b - c) < tolerance)
            {
                return "рівносторонній";
            }

            // Перевірка на прямокутний (теорема Піфагора)
            if (Math.Abs(side1 * side1 + side2 * side2 - side3 * side3) < tolerance)
            {
                return "прямокутний";
            }

            // Перевірка на рівнобедрений
            if (Math.Abs(a - b) < tolerance || Math.Abs(b - c) < tolerance || Math.Abs(a - c) < tolerance)
            {
                return "рівнобедрений";
            }

            return "довільний";
        }
    }
}