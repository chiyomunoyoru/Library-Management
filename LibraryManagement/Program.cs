using LibraryManagement.Models;
using LibraryManagement.UI;
using LibraryManagement.Managers;

class Program
{
    public static Dictionary<int, Book> Library = new Dictionary<int, Book>
    {
        {1, new (1, "FirstBook", "Someone", "First Redaction", "Really cool book.", "Education", 4.1m, new DateOnly(2023, 07, 12))}
    };

    public static BookManager manager = new BookManager(Library);
    static void Main(string[] args)
    {
        Console.WriteLine($"{manager.FindBookById(1).ShowBook()}");
        Console.ReadLine();
    }
}