using LibraryManagement.Managers.BookManagers;

namespace LibraryManagement.UI.ConsoleUIs;

public class ManageBooksUi
{
    private readonly BookManager _bookManager;
    public ManageBooksUi(BookManager manager, BookSearchManager searchManager)
    {
        _bookManager = manager;
    }

    public void Run()
    {
        
    }
}