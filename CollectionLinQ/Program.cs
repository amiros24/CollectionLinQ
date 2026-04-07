using System;
using System.Collections.Generic;
using System.Linq;

namespace CollectionsAndLinq
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
    }

    class Program
    {
        static List<Book> GetBooks()
        {
            return new List<Book>
            {
                new Book { Title = "C# Programming", Author = "John Doe", Year = 2012, Price = 650 },
                new Book { Title = "LINQ Basics", Author = "Jane Smith", Year = 2009, Price = 450 },
                new Book { Title = "Advanced C#", Author = "John Doe", Year = 2015, Price = 800 },
                new Book { Title = "Algorithms", Author = "Bob Johnson", Year = 2010, Price = 550 },
                new Book { Title = "Design Patterns", Author = "Jane Smith", Year = 2018, Price = 720 },
                new Book { Title = "C# Programming", Author = "John Doe", Year = 2020, Price = 900 },
                new Book { Title = "LINQ Basics", Author = "Jane Smith", Year = 2021, Price = 500 },
                new Book { Title = "Clean Code", Author = "Bob Johnson", Year = 2008, Price = 600 }
            };
        }

        static void Main()
        {
            var books = GetBooks();

            // Задание 1.1
            Console.WriteLine("=== Задание 1.1: Книги дороже 500 руб. после 2010 г. ===");
            var filteredBooks = books
                .Where(b => b.Price > 500 && b.Year > 2010)
                .OrderBy(b => b.Year);
            foreach (var book in filteredBooks)
                Console.WriteLine($"{book.Title} - {book.Author} - {book.Year} - {book.Price} руб.");

            // Задание 1.2
            Console.WriteLine("\n=== Задание 1.2: Группировка по авторам ===");
            var groupedByAuthor = books.GroupBy(b => b.Author);
            foreach (var group in groupedByAuthor)
            {
                Console.WriteLine($"\nАвтор: {group.Key}");
                Console.WriteLine($"  Средняя цена: {group.Average(b => b.Price):F2} руб.");
                Console.WriteLine($"  Количество книг: {group.Count()}");
                Console.WriteLine($"  Самая старая: {group.OrderBy(b => b.Year).First().Title} ({group.OrderBy(b => b.Year).First().Year})");
                Console.WriteLine($"  Самая новая: {group.OrderByDescending(b => b.Year).First().Title} ({group.OrderByDescending(b => b.Year).First().Year})");
            }

            // Задание 1.3
            Console.WriteLine("\n=== Задание 1.3: Статистика по годам ===");
            var statsByYear = books.GroupBy(b => b.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    TotalCost = g.Sum(b => b.Price),
                    MostExpensive = g.OrderByDescending(b => b.Price).First()
                });
            foreach (var stat in statsByYear.OrderBy(s => s.Year))
            {
                Console.WriteLine($"Год {stat.Year}: общая стоимость = {stat.TotalCost} руб., самая дорогая = {stat.MostExpensive.Title} ({stat.MostExpensive.Price} руб.)");
            }

            // Задание 1.4
            Console.WriteLine("\n=== Задание 1.4: Поиск дубликатов ===");
            var duplicates = books.GroupBy(b => new { b.Title, b.Author })
                .Where(g => g.Count() > 1)
                .Select(g => new { Book = g.Key, Count = g.Count() });
            foreach (var dup in duplicates)
            {
                Console.WriteLine($"Дубликат: {dup.Book.Title} - {dup.Book.Author}, количество: {dup.Count}");
            }
        }
    }
}