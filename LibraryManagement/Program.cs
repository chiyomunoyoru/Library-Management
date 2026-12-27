using LibraryManagement.Models;
using LibraryManagement.Managers.BookManagers;
using LibraryManagement.UI.ConsoleUIs;

namespace LibraryManagement;
class Program
{
    static readonly Dictionary<int, Book> Library = new Dictionary<int, Book>
    {
        {1, new (1, "FirstBook", "Someone", "First Redaction", "Really cool book.", "Education", 4.1m, new DateOnly(2023, 07, 12), "English")},
        {2, new (2, "New Book", "Second author", "First Redaction", "Not really cool book.", "Education", 3.6m, new DateOnly(2024, 7, 24), "English")},
        {3, new (3, "Third Book", "Second author", "Second Redaction", "Cool book. Not cool as FirstBook but actually cool.", "Fantasy", 4.9m, new DateOnly(2026, 5, 12), "English")}
    };

    static readonly BookManager Manager = new BookManager(Library);
    static readonly BookSearchManager SearchManager = new BookSearchManager(Library);
    
    private static readonly ConsoleUi ConsoleUi = new ConsoleUi(Manager, SearchManager);
    static void Main()
    {
        ConsoleUi.Run();
    }
}