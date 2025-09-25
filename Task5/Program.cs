using System;

namespace Task5
{
    public class Program
    {
        private static Random random = new Random();

        public static void Main(string[] args)
        {
            // Створюємо тестові дані - 4 групи з різною кількістю студентів
            int[][] groups = GenerateTestGroups();

            Console.WriteLine("Статистика по групах:");
            PrintGroupStatistics(groups);
        }

        private static int[][] GenerateTestGroups()
        {
            // Створюємо 4 групи
            int[][] groups = new int[4][];

            // Група 1: 15 студентів
            groups[0] = GenerateMarks(15, 60, 100);

            // Група 2: 12 студентів  
            groups[1] = GenerateMarks(12, 50, 95);

            // Група 3: 20 студентів
            groups[2] = GenerateMarks(20, 90, 100);

            // Група 4: 18 студентів
            groups[3] = GenerateMarks(18, 70, 98);

            return groups;
        }

        private static int[] GenerateMarks(int studentCount, int minMark, int maxMark)
        {
            int[] marks = new int[studentCount];
            for (int i = 0; i < studentCount; i++)
            {
                marks[i] = random.Next(minMark, maxMark + 1);
            }
            return marks;
        }

        public static double GetAverage(int[] marks)
        {
            if (marks.Length == 0) return 0;

            int sum = 0;
            foreach (int mark in marks)
            {
                sum += mark;
            }
            return (double)sum / marks.Length;
        }

        public static int GetMin(int[] marks)
        {
            if (marks.Length == 0)
                throw new ArgumentException("Масив оцінок не може бути порожнім");

            int min = marks[0];
            for (int i = 1; i < marks.Length; i++)
            {
                if (marks[i] < min)
                    min = marks[i];
            }
            return min;
        }

        public static int GetMax(int[] marks)
        {
            if (marks.Length == 0)
                throw new ArgumentException("Масив оцінок не може бути порожнім");

            int max = marks[0];
            for (int i = 1; i < marks.Length; i++)
            {
                if (marks[i] > max)
                    max = marks[i];
            }
            return max;
        }

        public static void PrintGroupStatistics(int[][] groups)
        {
            for (int i = 0; i < groups.Length; i++)
            {
                double average = GetAverage(groups[i]);
                int min = GetMin(groups[i]);
                int max = GetMax(groups[i]);

                Console.WriteLine($"Група {i + 1}: Середній = {average:F0}, Мінімальний = {min}, Максимальний = {max}");
            }
        }
    }
}