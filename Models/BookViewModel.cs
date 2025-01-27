namespace task5.Models;

public class BookViewModel
{
    public List<Book>? Books { get; set; }
    public int CurrentPage { get; set; }
    public int TotalItems { get; set; }
    public int BaseSeed { get; set; }
}