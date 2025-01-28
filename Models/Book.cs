namespace task5.Models;

public class Book
{
    public string? ISBN { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public string? Cover { get; set; }
    public int Likes { get; set; }
    public int Year { get; set; }
    public int Index { get; set; }
    public List<string>? Reviews { get; set; }
}

