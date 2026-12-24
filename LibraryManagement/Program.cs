using LibraryManagement.Models;
using LibraryManagement.Managers.BookManagers;
using LibraryManagement.UI.ConsoleUIs;

class Program
{
    static Dictionary<int, Book> Library = new Dictionary<int, Book>
    {
        {1, new (1, "FirstBook", "Someone", "First Redaction", "Really cool book.", "Education", 4.1m, new DateOnly(2023, 07, 12), "English")}
    };

    static BookManager manager = new BookManager(Library);
    static BookSearchManager searchManager = new BookSearchManager(Library);
    
    static ConsoleUi consoleui = new ConsoleUi(manager, searchManager);
    static void Main(string[] args)
    {
        consoleui.Run();
    }
}