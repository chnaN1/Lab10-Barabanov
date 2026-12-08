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

            Console.WriteLine("Шаг 3. Массив строк:");

            string[] students = { "Аня", "Борис", "Вера", "Глеб" };
            int count = 0;

            foreach (string student in students)
            {
                Console.WriteLine(student);
                count++;
            }

            Console.WriteLine($"Учеников: {count}");
            Console.WriteLine();

            Console.WriteLine("Шаг 4. Ограничение foreach:");

            int[] points = { 10, 20, 30 };

            for (int i = 0; i < points.Length; i++)
            {
                points[i] += 5;
            }

            foreach (int point in points)
            {
                Console.WriteLine(point);
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 5. Нумерация элементов вручную:");

            int number = 1;

            foreach (string student in students)
            {
                Console.WriteLine($"{number}. {student}");
                number++;
            }
            Console.WriteLine();

            Console.WriteLine("Задача В. Гласные в слове:");

            string word = "Программирование";
            string vowels = "аеёиоуыэюя";
            int vowelCount = 0;

            foreach (char letter in word.ToLower())
            {
                if (vowels.Contains(letter))
                {
                    vowelCount++;
                }
            }

            Console.WriteLine($"В слове {word} гласных: {vowelCount}");
            Console.WriteLine();

            Console.WriteLine("Задача Г. Наибольшая оценка:");

            int maxGrade = grades[0];

            foreach (int grade in grades)
            {
                if (grade > maxGrade)
                {
                    maxGrade = grade;
                }
            }

            Console.WriteLine($"Наибольшая оценка: {maxGrade}");
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);

            Console.WriteLine("Дополнительное задание. Журнал оценок класса:");
            ClassJournal();
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Средняя температура за неделю:");

            double[] temperatures = { 12.5, 14.0, 11.2, 9.8, 13.4, 15.1, 16.0 };
            double sum = 0;

            foreach (double temperature in temperatures)
            {
                sum += temperature;
            }

            Console.WriteLine($"Средняя температура: {sum / temperatures.Length:F1}");
            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Пронумерованный список участников:");

            string[] names = { "Аня", "Борис", "Вера", "Глеб", "Дина" };
            int number = 1;

            foreach (string name in names)
            {
                Console.WriteLine($"{number}. {name}");
                number++;
            }

            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Подсчёт согласных букв:");

            string word = "Молоко";
            string vowels = "аеёиоуыэюя";
            int consonants = 0;

            foreach (char letter in word.ToLower())
            {
                if (!vowels.Contains(letter))
                {
                    consonants++;
                }
            }

            Console.WriteLine($"В слове {word} согласных: {consonants}");
            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Дорогие товары:");

            int[] prices = { 250, 800, 1200, 400, 950 };
            int total = 0;
            int expensive = 0;

            foreach (int price in prices)
            {
                total += price;

                if (price > 500)
                {
                    expensive++;
                }
            }

            Console.WriteLine($"Общая сумма: {total}");
            Console.WriteLine($"Товаров дороже 500: {expensive}");
            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Поиск элемента:");

            string[] books = { "Война и мир", "Преступление и наказание", "Идиот" };
            string search = "Идиот";
            bool found = false;

            foreach (string book in books)
            {
                if (book == search)
                {
                    found = true;
                }
            }

            if (found)
            {
                Console.WriteLine("Найдено");
            }
            else
            {
                Console.WriteLine("Не найдено");
            }

            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Максимум и минимум:");

            int[] scores = { 120, 450, 80, 300, 210 };
            int max = scores[0];
            int min = scores[0];

            foreach (int score in scores)
            {
                if (score > max)
                {
                    max = score;
                }

                if (score < min)
                {
                    min = score;
                }
            }

            Console.WriteLine($"Максимум: {max}, минимум: {min}");
            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Подсчёт пятёрок:");

            int[] grades = { 5, 4, 5, 3, 5, 2, 5 };
            int fives = 0;

            foreach (int grade in grades)
            {
                if (grade == 5)
                {
                    fives++;
                }
            }

            Console.WriteLine($"Пятёрок: {fives}");
            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Слово в обратном порядке:");

            string word = "Программирование";

            for (int i = word.Length - 1; i >= 0; i--)
            {
                Console.Write(word[i]);
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Исправление через for:");

            int[] values = { 3, 7, 11 };

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = values[i] + 1;
            }

            foreach (int value in values)
            {
                Console.WriteLine(value);
            }

            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Подсчёт выходных дней:");

            string[] days = { "понедельник", "суббота", "вторник", "воскресенье", "среда" };
            int weekends = 0;

            foreach (string day in days)
            {
                if (day == "суббота" || day == "воскресенье")
                {
                    weekends++;
                }
            }

            Console.WriteLine($"Выходных дней: {weekends}");
            Console.WriteLine();
        }

        static void ClassJournal()
        {
            string[] names = { "Аня", "Борис", "Вера", "Глеб" };
            int[] grades = { 5, 4, 3, 5 };

            int sum = 0;
            int bestGrade = grades[0];
            string bestName = names[0];

            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"{names[i]} - {grades[i]}");
                sum += grades[i];

                if (grades[i] > bestGrade)
                {
                    bestGrade = grades[i];
                    bestName = names[i];
                }
            }

            Console.WriteLine($"Средний балл: {(double)sum / grades.Length:F2}");
            Console.WriteLine($"Лучший ученик: {bestName} ({bestGrade})");
        }
    }
}
