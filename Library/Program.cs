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
            int[] ids = new int[Capacity];
            string[] titles = new string[Capacity];
            string[] authors = new string[Capacity];
            int[] years = new int[Capacity];
            int[] genreIds = new int[Capacity];
            int[] copies = new int[Capacity];
            bool[] isIssued = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;

            while (running)
            {
                ShowMenu();

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllBooks(ids, titles, authors, years, genreIds, copies, isIssued, count);
                        Pause();
                        break;

                    case "2":
                        AddBook(ids, titles, authors, years, genreIds, copies, isIssued, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        Console.WriteLine("Цей пункт меню поки не зроблено (буде реалізовано в наступних роботах).");
                        Pause();
                        break;

                    case "10":
                        SeedBooks(ids, titles, authors, years, genreIds, copies, isIssued, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                        case "11":ShowAbout(); Pause();break;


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

        static void ShowMenu()
        {
            Console.WriteLine("=== Бібліотека ===");
            Console.WriteLine("1 — показати всі книги");
            Console.WriteLine("2 — додати книгу");
            Console.WriteLine("3 — знайти книгу (поки не зроблено)");
            Console.WriteLine("4 — змінити книгу (поки не зроблено)");
            Console.WriteLine("5 — видалити книгу (поки не зроблено)");
            Console.WriteLine("6 — зведена таблиця (поки не зроблено)");
            Console.WriteLine("7 — зберегти у файл (поки не зроблено)");
            Console.WriteLine("8 — завантажити з файлу (поки не зроблено)");
            Console.WriteLine("9 — експорт у CSV (поки не зроблено)");
            Console.WriteLine("10 — заповнити тестовими даними (6 книг)");
            Console.WriteLine("11 — про програму");
            Console.WriteLine("0 — вихід");
            Console.Write("\nВаш вибір: ");
        }

        // Чистий розрахунковий метод (Рівень Б): рахує кількість виданих книг і повертає число
        static int CountIssuedBooks(bool[] isIssued, int count)
        {
            int issuedTotal = 0;
            for (int i = 0; i < count; i++)
            {
                if (isIssued[i])
                {
                    issuedTotal++;
                }
            }
            return issuedTotal;
        }

        // Чистий розрахунковий метод (Рівень Б): рахує загальну кількість примірників у фонді
        static int CountTotalCopies(int[] copies, int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                total += copies[i];
            }
            return total;
        }

        static void PrintAllBooks(
            int[] ids, string[] titles, string[] authors, int[] years,
            int[] genreIds, int[] copies, bool[] isIssued, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає. Додайте книгу (пункт 2) або заповніть тестові дані (пункт 10).");
                return;
            }

            Console.WriteLine($"| {"№",4} | {"Назва",-24} | {"Автор",-18} | {"Рік",4} | {"Жанр",4} | {"Прим.",5} | {"Видана",6} |");
            Console.WriteLine(new string('-', 85));

            for (int i = 0; i < count; i++)
            {
                string issuedText = isIssued[i] ? "так" : "ні";
                Console.WriteLine($"| {ids[i],4} | {titles[i],-24} | {authors[i],-18} | {years[i],4} | {genreIds[i],4} | {copies[i],5} | {issuedText,6} |");
            }

            Console.WriteLine(new string('-', 85));

            int totalCopies = CountTotalCopies(copies, count);
            int issuedCount = CountIssuedBooks(isIssued, count);
            Console.WriteLine($"Записів: {count}. Загальна кількість примірників: {totalCopies}. Видано найменувань: {issuedCount}.");
        }

       
        // Пауза та очищення екрана після виконання дії
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

      
        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length >= 2)
                {
                    return input;
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім (мінімум 2 символи).");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLower();
                if (input == "так") return true;
                if (input == "ні") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void AddBook(
    int[] ids, string[] titles, string[] authors, int[] years,
    int[] genreIds, int[] copies, bool[] isIssued,
    ref int count, ref int nextId, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: сховище заповнене (максимум 100 книг).");
                return;
            }

            Console.WriteLine("=== Додавання нової книги ===");
            string title = ReadNonEmptyString("Назва книги: ");
            string author = ReadNonEmptyString("Автор: ");
            int year = ReadInt($"Рік видання (1900..{DateTime.Now.Year}): ", 1900, DateTime.Now.Year);
            int genreId = ReadInt("Код жанру (1 — пригоди, 2 — роман, 3 — драма, 4 — поезія, 5 — фантастика): ", 1, 5);
            int copyCount = ReadInt("Кількість примірників (0..1000): ", 0, 1000);
            bool issued = ReadBool("Чи видана зараз (так/ні): ");

            ids[count] = nextId;
            titles[count] = title;
            authors[count] = author;
            years[count] = year;
            genreIds[count] = genreId;
            copies[count] = copyCount;
            isIssued[count] = issued;

            count++;
            nextId++;

            Console.WriteLine($"\nУспішно додано книгу №{ids[count - 1]} («{title}»).");
        }

        static void SeedBooks(
    int[] ids, string[] titles, string[] authors, int[] years,
    int[] genreIds, int[] copies, bool[] isIssued,
    ref int count, ref int nextId, int capacity)
        {
            string[] sampleTitles = { "Тигролови", "Місто", "Лісова пісня", "Кобзар", "Захар Беркут", "Тіні забутих предків" };
            string[] sampleAuthors = { "Багряний І.", "Підмогильний В.", "Українка Л.", "Шевченко Т.", "Франко І.", "Коцюбинський М." };
            int[] sampleYears = { 1944, 1928, 1911, 1907, 1918, 1911 };
            int[] sampleGenres = { 1, 2, 3, 4, 1, 2 };
            int[] sampleCopies = { 3, 2, 5, 10, 4, 6 };
            bool[] sampleIssued = { true, false, true, false, true, false };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count >= capacity) break;

                ids[count] = nextId;
                titles[count] = sampleTitles[i];
                authors[count] = sampleAuthors[i];
                years[count] = sampleYears[i];
                genreIds[count] = sampleGenres[i];
                copies[count] = sampleCopies[i];
                isIssued[count] = sampleIssued[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в бібліотеці: {count}.");
        }
        
        
        //  Довідка 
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
        
        

    }
}