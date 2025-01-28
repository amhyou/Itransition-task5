using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using task5.Models;
using Bogus;

namespace task5.Controllers;

public class HomeController : Controller
{
    private static int _initialSeedNumber = 0;
    private static int _seedNumber;
    private static string _language = "en";
    private static double _likes = 2;
    private static double _reviews = 2;

    private static readonly int _initialPageSize = 20;
    private static readonly int _subsequentPageSize = 10;

    private static List<string> _isbns = new List<string>();
    private static List<string> _titles = new List<string>();
    private static List<string> _authors = new List<string>();
    private static List<string> _publishers = new List<string>();
    private static List<string> _covers = new List<string>();
    private static List<string> _reviewsList = new List<string>();


    public HomeController()
    {
        if (_isbns.Count == 0)
        {
            var csvDataDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var booksPath = Path.Combine(csvDataDirectory, "CsvData", "books.csv");
            ReadBookDataFromCsv(booksPath, 200000);
        }
        if (_reviewsList.Count == 0)
        {
            var csvDataDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var reviewsPath = Path.Combine(csvDataDirectory, "CsvData", "reviews.csv");
            ReadReviewDataFromCsv(reviewsPath, 45000);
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
                var line = reader.ReadLine()!;
                var values = line.Split(';');

                _isbns.Add(values[0].Trim('"'));
                _titles.Add(values[1].Trim('"'));
                _authors.Add(values[2].Trim('"'));
                _publishers.Add(values[4].Trim('"'));
                _covers.Add(values[7].Trim('"'));

                lineCount++;
            }
        }
    }

    private void ReadReviewDataFromCsv(string filePath, int maxLines)
    {
        using (var reader = new StreamReader(filePath))
        {
            reader.ReadLine();

            int lineCount = 0;
            while (!reader.EndOfStream && lineCount < maxLines)
            {
                var line = reader.ReadLine()!;
                var values = line.Split(';');

                _reviewsList.Add(values[0].Trim('"'));

                lineCount++;
            }
        }
    }


    public IActionResult Index()
    {
        ViewBag.initialSeed = _initialSeedNumber;
        ViewBag.initialLikes = _likes;
        ViewBag.initialReviews = _reviews;
        ViewBag.language = _language;
        return View();
    }

    [HttpPost]
    public IActionResult GetBooks(int? page, int? seed, double? likes, double? reviews, string? language)
    {
        int currentPage = page ?? 1;
        int pageSize = currentPage == 1 ? _initialPageSize : _subsequentPageSize;

        if (seed.HasValue)
        {
            _initialSeedNumber = seed.Value;
            _seedNumber = seed.Value;
        }
        else if (language != null && _language != language)
        {
            _seedNumber = _initialSeedNumber;
            _language = language;
        }
        else if (page == 1)
        {
            _seedNumber = _initialSeedNumber;
        }

        _likes = likes.HasValue ? likes.Value : _likes;
        _reviews = reviews.HasValue ? reviews.Value : _reviews;

        var books = new List<Book>();

        if (_language == "en")
        {
            var random = new Random(_seedNumber);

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
                    Likes = RandomRound(_likes),
                    Reviews = new List<string>()
                };
                var rnd = new Random();
                for (int j = 0; j < RandomRound(_reviews); j++)
                {
                    int reviewIndex = rnd.Next() % _reviewsList.Count;
                    book.Reviews.Add(_reviewsList[reviewIndex]);
                }
                books.Add(book);
            }
            _seedNumber = random.Next();
        }
        else
        {
            Randomizer.Seed = new Random(_seedNumber + _language.Length);

            var faker = new Faker();
            var bookFaker = new Faker<Book>()
                .RuleFor(b => b.ISBN, f => f.Commerce.Ean13())
                .RuleFor(b => b.Title, f => f.Lorem.Sentence(3, 5))
                .RuleFor(b => b.Author, f => $"{f.Name.FirstName()} {f.Name.LastName()}")
                .RuleFor(b => b.Publisher, f => f.Company.CompanyName())
                .RuleFor(b => b.Cover, f => f.Image.PicsumUrl(200, 300))
                .RuleFor(b => b.Year, f => f.Random.Int(1800, 2020))
                .RuleFor(b => b.Likes, f => RandomRound(_likes))
                .RuleFor(b => b.Reviews, f => GenerateReviews(RandomRound(_reviews)));

            for (int i = 0; i < pageSize; i++)
            {
                var book = bookFaker.Generate();
                book.Index = i + 1 + (currentPage - 1) * 10 + 10 * (currentPage == 1 ? 0 : 1);
                books.Add(book);
            }
            _seedNumber = Randomizer.Seed.Next();
        }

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

    static List<string> GenerateReviews(int reviewCount)
    {
        var f = new Faker();
        var reviews = new List<string>();
        for (int i = 0; i < reviewCount; i++)
        {
            reviews.Add(f.Lorem.Sentence(8));
        }
        return reviews;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
