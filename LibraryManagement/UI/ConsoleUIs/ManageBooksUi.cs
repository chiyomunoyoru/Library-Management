using LibraryManagement.Managers.BookManagers;
using LibraryManagement.Models;

namespace LibraryManagement.UI.ConsoleUIs;

public class ManageBooksUi
{
    private readonly string _mDash = new ('-', 10);
    
    private readonly BookManager _bookManager;
    private readonly UpdateBookUi _updateBook;

    public ManageBooksUi(BookManager manager)
    {
        _bookManager = manager;
        _updateBook = new UpdateBookUi(manager);
    }

    public void Run()
    {
        bool mActive = true;
        while (mActive)
        {
            Console.Clear();
            Console.WriteLine($"\n {_mDash} Management the library {_mDash} \n" +
                              $"\n Choose the option \n" +
                              $"\n ab - Add book to library." +
                              $"\n rb - Remove book from library." +
                              $"\n\n ub - Update book menu." +
                              $"\n\n rtn - Return to main menu.\n");
            string? userInput = Console.ReadLine();

            try
            {
                switch (userInput)
                {
                    case "ab":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_mDash} Set the Id {_mDash}\n" +
                                          $"\n Set id: \n");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException("Invalid id");

                        Console.WriteLine("\n Set title: \n");

                        string? title = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(title))
                            throw new ArgumentException($"\n {_mDash} Invalid title. {_mDash} \n");

                        Console.WriteLine("\n Set author \n");

                        string? author = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(author))
                            throw new ArgumentException($"\n {_mDash} Invalid author. {_mDash} \n");

                        Console.WriteLine($"\n {_mDash} Set publisher: {_mDash} \n");

                        string? publisher = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(publisher))
                            throw new ArgumentException($"\n {_mDash} Invalid publisher. {_mDash} \n");

                        Console.WriteLine("\n Set Description: \n");

                        string? description = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(description))
                            throw new ArgumentException($"\n {_mDash} Invalid description. {_mDash} \n");

                        Console.WriteLine("\n Set genre: \n");

                        string? genre = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(genre))
                            throw new ArgumentException($"\n {_mDash} Invalid genre. {_mDash} \n");

                        Console.WriteLine("\n Enter rating: \n");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal rating))
                            throw new ArgumentException($"\n {_mDash} Invalid rating {_mDash} \n");

                        Console.WriteLine("\n Set language: \n");
                        string? language = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(language))
                            throw new ArgumentException($"\n {_mDash} Invalid language. {_mDash} \n");

                        DateOnly releaseDate;

                        Console.WriteLine($"\n Lets set date. \n" +
                                          $"\n Set year (yyyy): \n");
                        if (!int.TryParse(Console.ReadLine(), out int year))
                            throw new ArgumentException($"\n {_mDash} Invalid year. {_mDash} \n");

                        Console.WriteLine($"\n Set month: \n");

                        if (!int.TryParse(Console.ReadLine(), out int month))
                            throw new ArgumentException($"\n {_mDash} Invalid month. {_mDash} \n");

                        Console.WriteLine($"\n Set day: \n");
                        if (!int.TryParse(Console.ReadLine(), out int day))
                            throw new ArgumentException($"\n {_mDash} Invalid day. {_mDash} \n");

                        try
                        {
                            releaseDate = new DateOnly(year, month, day);
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                            throw new ArgumentException($"\n {_mDash} Invalid release date. {_mDash} \n");
                        }

                        Book addBook = new Book(id, title, author, publisher, description, genre, rating, releaseDate,
                            language);
                        _bookManager.AddBook(addBook);

                        Console.WriteLine(
                            $"\n {_mDash} Added book successfully! Press enter to return to menu... {_mDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "rb":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_mDash} Removing book from library. {_mDash} \n" +
                                          $"\n Enter id: \n");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_mDash} Invalid id. {_mDash} \n");

                        _bookManager.RemoveBookById(id);

                        Console.WriteLine(
                            $"\n {_mDash} Removed book successfully! Press enter to return to main menu... {_mDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "rtn":
                    {
                        Console.WriteLine(
                            $"\n {_mDash} Returning to main menu. Press enter to continue... {_mDash} \n");
                        Console.ReadLine();
                        mActive = false;
                        break;
                    }
                    case "ub":
                    {
                        _updateBook.Run();
                        break;
                    }
                    default:
                    {
                        Console.WriteLine($"\n {_mDash} Unknown operation. Press enter to try again... {_mDash} \n");
                        Console.ReadLine();
                        continue;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"{ex.Message} \n Press enter to continue... \n");
                Console.ReadLine();
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"\n {_mDash} {ex.Message} {_mDash} \n\n Press enter to continue... \n");
                Console.ReadLine();
            }
        }
    }
}