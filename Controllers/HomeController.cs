using Microsoft.AspNetCore.Mvc;
using task5.Models;
using System.Globalization;

namespace task5.Controllers;

public class HomeController : Controller
{
    private int _seedNumber = new Random().Next(1, 10);

    private double _likes = 2;
    private int _reviews = 2;
    private readonly int _initialPageSize = 20;
    private readonly int _subsequentPageSize = 10;

    private static List<string> _isbns = new List<string>();
    private static List<string> _titles = new List<string>();
    private static List<string> _authors = new List<string>();
    private static List<string> _publishers = new List<string>();
    private static List<string> _covers = new List<string>();

    public HomeController()
    {
        if (_isbns.Count == 0)
        {
            ReadBookDataFromCsv("books.csv", 100000);
        }
    }

    private void ReadBookDataFromCsv(string filePath, int maxLines)
    {
        using (var reader = new StreamReader(filePath))
        {
            reader.ReadLine();

            int lineCount = 0;
            while (!reader.EndOfStream && lineCount < maxLines)
            {
                var line = reader.ReadLine();
                var values = line.Split(';');

                _isbns.Add(values[0].Trim('"'));
                _titles.Add(values[1].Trim('"'));
                _authors.Add(values[2].Trim('"'));
                _publishers.Add(values[4].Trim('"'));
                _covers.Add(values[7].Trim('"'));

                lineCount++;
            }
        }
        Console.WriteLine(_titles[0]);
    }


    public IActionResult Index()
    {
        ViewBag.initialSeed = _seedNumber;
        ViewBag.initialLikes = _likes;
        ViewBag.initialReviews = _reviews;
        return View();
    }

    [HttpPost]
    public IActionResult GetBooks(int? page, int? seed, double? likes, int? reviews)
    {
        int currentPage = page ?? 1;
        int pageSize = currentPage == 1 ? _initialPageSize : _subsequentPageSize;

        _seedNumber = seed.HasValue ? seed.Value : _seedNumber;
        _likes = likes.HasValue ? likes.Value : _likes;
        _reviews = reviews.HasValue ? reviews.Value : _reviews;

        var random = new Random(_seedNumber);
        var books = new List<Book>();

        for (int i = 0; i < pageSize; i++)
        {
            int isbnIndex = random.Next() % _isbns.Count;
            int titleIndex = random.Next() % _titles.Count;
            int authorIndex = random.Next() % _authors.Count;
            int publisherIndex = random.Next() % _publishers.Count;

            var book = new Book
            {
                ISBN = _isbns[isbnIndex],
                Title = _titles[titleIndex],
                Author = _authors[authorIndex],
                Publisher = _publishers[publisherIndex],
                Cover = _covers[titleIndex],
                Year = random.Next(1800, 2020),
                Index = i + 1 + (currentPage - 1) * 10 + 10 * (currentPage == 1 ? 0 : 1),
                Likes = RandomRound(_likes)
            };
            Console.WriteLine(book.Likes);
            books.Add(book);
        }
        Console.WriteLine("------------");
        _seedNumber = books.Last().Year;
        return PartialView("_BookListPartial", books);
    }

    public static int RandomRound(double num)
    {
        int lower = (int)Math.Floor(num);
        int upper = (int)Math.Ceiling(num);

        if (lower == upper)
        {
            return lower;
        }

        double probability = num - lower;
        return new Random().NextDouble() < probability ? upper : lower;
    }
}
