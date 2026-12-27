using LibraryManagement.Managers.BookManagers;

namespace LibraryManagement.UI.ConsoleUIs;

public class ConsoleUi
{
    private readonly BookManager _manager;
    private readonly BookSearchManager _searchManager;

    private void ShowBooks(BookManager manager)
    {
        var books = manager.ShowBooks().ToList();
        
        Console.Clear();
        Console.Write("\x1b[3J");
        Console.WriteLine($"\n {_rDash} There is {books.Count()} books {_rDash} \n");
        
        foreach (var book in books)
        {
            Console.WriteLine($"\n{book.ShowBook()}\n");
        }
        
        Console.WriteLine($"\n {_rDash} Press enter to continue... {_rDash} \n");
        Console.ReadLine();
    }
    
    public ConsoleUi(BookManager manager, BookSearchManager searchManager)
    {
        _manager = manager;
        _searchManager = searchManager;
    }
    
    private readonly string _rDash = new ('-', 15);
    
    public void Run()
    {
        FindBookUi findBook = new FindBookUi(_searchManager);
        ManageBooksUi manageBooks = new ManageBooksUi(_manager);
        
        bool uiActive = true;

        while (uiActive)
        {
            Console.Clear();
            Console.WriteLine($"\n {_rDash} WELCOME TO LIBRARY {_rDash} \n" +
                              $"\n Choose the option \n " +
                              $"\n fb - Find book." +
                              $"\n sa - Show all books from library." +
                              $"\n\n ml - Manage library.\n" +
                              $"\n\n ext - Exit.\n");
        
            string? userInput = Console.ReadLine();

            switch (userInput)
            {
                case "fb": findBook.Run(); break;
                case "sa": ShowBooks(_manager); break;
                case "ml": manageBooks.Run(); break;
                case "ext":
                {
                    Console.WriteLine($"\n {_rDash} Leaving from program. Press enter to continue... {_rDash} \n");
                    Console.ReadLine();
                    uiActive = false;
                    break;
                }
                default:
                {
                    Console.WriteLine($"\n {_rDash} Unknown option. Press enter to try again... {_rDash} \n");
                    Console.ReadLine();
                    continue;
                }
            }
        }
    }
}