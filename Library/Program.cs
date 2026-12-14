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

            bool running = true;

            while (running)
            {
                Console.WriteLine("Бібліотека");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — розрахунок штрафу за прострочення (табулювання)");
                Console.WriteLine("3 — статистика видачі книг за жанрами та днями (таблиця)");
                Console.WriteLine("0 — вихід");
                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        Console.WriteLine("Пункт 2: Поки не зроблено.");
                        Pause();
                        break;

                    case "3":
                        Console.WriteLine("Пункт 3: Поки не зроблено.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пауза та очищення екрана після виконання дії
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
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
    }
}