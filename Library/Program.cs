using System;
using System.Text;

namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] fines = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout();Pause();break;

                    case "2":RunFineTabulation();Pause();break;

                    case "3": RunBooksIssuanceTable();Pause();break;

                    case "0":running = false;Console.WriteLine("Роботу завершено. До побачення!");break;

                    default: Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз.");Pause();break;
                }
            }
        }

        static void ShowMenu() 
        {
            Console.WriteLine("Бібліотека");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — розрахунок штрафу за прострочення (табулювання)");
            Console.WriteLine("3 — статистика видачі книг за жанрами та днями (таблиця)");
            Console.WriteLine("0 — вихід");
            Console.Write("\nВаш вибір: ");

        }

        // Метод тільки рахує і повертає значення 
        static double CalculateFine(double weeks)
        {
            return 10.0 + weeks * 15.0;
        }
        // Пауза та очищення екрана після виконання дії
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void AddFine(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: сховище заповнене (максимум 100 записів).");
                return;
            }
            values[count] = newValue;
            count++;
        }

        static void PrintFines(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список штрафів порожній.");
                return;
            }

            Console.WriteLine($"| {"№",4} | {"Сума штрафу (грн)",18} |");
            Console.WriteLine(new string('-', 27));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"| {i + 1,4} | {values[i],18:F2} |");
            }
            Console.WriteLine(new string('-', 27));
        }

        // Пункт 1: Довідка 
        static void ShowAbout()
        {
            Console.WriteLine("Довідка про застосунок");
            Console.WriteLine("Тема проєкту: №1 — Бібліотека");
            Console.WriteLine("Призначення: облік книжкового фонду та видачі книг читачам.");
            Console.WriteLine("Сутності системи: Користувач, Книга (головна), Жанр (довідник).");
            Console.WriteLine("\nПоля головної сутності «Книга» (7 полів):");
            Console.WriteLine("  1. int    — інвентарний номер (призначається автоматично)");
            Console.WriteLine("  2. string — назва книги");
            Console.WriteLine("  3. string — автор");
            Console.WriteLine("  4. int    — рік видання");
            Console.WriteLine("  5. int    — код жанру (посилання на довідник жанрів)");
            Console.WriteLine("  6. int    — кількість примірників");
            Console.WriteLine("  7. bool   — чи видана зараз (так / ні)");
            Console.WriteLine("\nПідсумкова величина: кількість книг кожного жанру та книги, видані понад 14 днів.");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!double.TryParse(Console.ReadLine(), out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число (дробове через кому).");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
        // Зчитує параметри і викликає побудову таблиці
        static void RunFineTabulation()
        {
            Console.WriteLine("Розрахунок штрафу за прострочення повернення");
            double from = ReadDouble("Введіть початковий термін (тижнів, від 0,1 до 50): ", 0.1, 50.0);
            double to = ReadDouble($"Введіть кінцевий термін (від {from} до 100): ", from, 100.0);
            double step = ReadDouble("Введіть крок (від 0,1 до 10): ", 0.1, 10.0);
            Console.WriteLine();

            ShowFineTable(from, to, step);
        }

        // Метод табулювання з трьома параметрами
        static void ShowFineTable(double from, double to, double step)
        {
            Console.WriteLine($"| {"Тижні",10} | {"Штраф (грн)",15} |");
            Console.WriteLine(new string('-', 31));

            for (double weeks = from; weeks <= to + 1e-9; weeks += step)
            {
                double fine = CalculateFine(weeks);
                Console.WriteLine($"| {weeks,10:F2} | {fine,15:F2} |");
            }
            Console.WriteLine(new string('-', 31));
        }
       static void RunBooksIssuanceTable()
        {
            Console.WriteLine("=== Статистика видачі книг за жанрами та днями тижня ===");
            int rows = ReadInt("Введіть кількість жанрів (1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (1..14): ", 1, 14);
            Console.WriteLine();

            ShowBooksIssuanceTable(rows, cols);
        }

        static void ShowBooksIssuanceTable(int rows, int cols)
        {
            Console.Write($"{"",10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",9}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 10 + cols * 9 + 10));

            for (int row = 1; row <= rows; row++)
            {
                Console.Write($"{$"Жанр {row}",-10}");
                int rowSum = 0;

                for (int col = 1; col <= cols; col++)
                {
                    int booksIssued = row * 2 + col;
                    rowSum += booksIssued;
                    Console.Write($"{booksIssued,9}");
                }
                Console.WriteLine($"{rowSum,10}");
            }

            Console.WriteLine(new string('-', 10 + cols * 9 + 10));
            Console.Write($"{"Разом",-10}");
            int grandTotal = 0;

            for (int col = 1; col <= cols; col++)
            {
                int colSum = 0;
                for (int row = 1; row <= rows; row++)
                {
                    colSum += row * 2 + col;
                }
                grandTotal += colSum;
                Console.Write($"{colSum,9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

    }
}