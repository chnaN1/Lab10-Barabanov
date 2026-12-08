using System;
using System.Linq;

namespace Lab10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. foreach по строке:");

            string subject = "Информатика";

            foreach (char letter in subject)
            {
                Console.WriteLine(letter);
            }

            Console.WriteLine($"Букв в слове: {subject.Length}");
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Массив и foreach:");

            int[] grades = { 5, 4, 3, 5, 4, 2 };
            int sum = 0;

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
                sum += grade;
            }

            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine($"Средний балл: {(double)sum / grades.Length:F2}");
            Console.WriteLine();
        }
    }
}
