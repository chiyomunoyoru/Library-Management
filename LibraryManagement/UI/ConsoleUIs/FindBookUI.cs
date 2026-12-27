using LibraryManagement.Managers.BookManagers;

namespace LibraryManagement.UI.ConsoleUIs;

public class FindBookUi
{
    private readonly string _fDash = new ('-', 10);
    
    private readonly BookSearchManager _searchManager;
    public FindBookUi(BookSearchManager searchManager) { _searchManager = searchManager; }
    
    public void Run()
    {
        bool fActive = true;
        while (fActive)
        {
            Console.Clear();
            Console.WriteLine($"\n {_fDash} Searching your book {_fDash} \n" +
                              $"\n Choose the option \n" +
                              $"\n fi - Find book by id." +
                              $"\n ft - Find books by title." +
                              $"\n fg - Find books by genre." +
                              $"\n fa - Find books by author." +
                              $"\n fp - Find books by publisher." +
                              $"\n fl - Find books by language." +
                              $"\n\n rtn - Return to main menu.\n");
            string? userInput = Console.ReadLine();

            try
            {
                switch (userInput)
                {
                    case "fi":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by Id {_fDash} \n" +
                                          $"\n Enter Id:\n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine($"\n {_fDash} Invalid Id. Press enter to try again... {_fDash} \n");
                            Console.ReadLine();
                            continue;
                        }

                        var book =  _searchManager.SearchBookById(id);
                        
                        Console.Write($"\n {_fDash} The book has been successfully found! {_fDash} \n" +
                                      $"\n{book.ShowBook()} \n" +
                                      $"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "ft":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by title {_fDash} \n" +
                                          $"\n Enter title:\n");
                        string? title = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(title))
                            throw new ArgumentException("Invalid title.");
                        
                        var books =  _searchManager.SearchBookByTitle(title);

                        if (books.Count == 0)
                        {
                            Console.WriteLine($"\n {_fDash} There is no books with title: {title}. {_fDash} \n");
                        }
                        else if (books.Count == 1)
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\n {_fDash} The books has been successfully found! There is {books.Count} books {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        
                        Console.WriteLine($"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "fg":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by genre {_fDash} \n" +
                                          $"\n Enter genre:\n");
                        string? genre = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(genre))
                            throw new ArgumentException("Invalid genre.");
                        
                        var books =  _searchManager.SearchBookByGenre(genre);

                        if (books.Count == 0)
                            Console.WriteLine($"\n {_fDash} There is no books with genre: {genre}. {_fDash} \n");
                        else if (books.Count == 1)
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\n {_fDash} The books has been successfully found! There is {books.Count} books. {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }

                        Console.WriteLine($"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "fa":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by author {_fDash} \n" +
                                          $"\n Enter author:\n");
                        string? author = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(author))
                            throw new ArgumentException("Invalid author.");
                        
                        var books =  _searchManager.SearchBookByAuthor(author);

                        if (books.Count == 0)
                            Console.WriteLine($"\n {_fDash} There is no books by: {author}. {_fDash} \n");
                        else if (books.Count == 1)
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! There is {books.Count} books. {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }

                        Console.WriteLine($"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "fp":
                    {
                        Console.Clear(); 
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by publisher {_fDash} \n" +
                                          $"\n Enter publisher:\n");
                        string? publisher = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(publisher))
                            throw new ArgumentException("Invalid publisher.");
                        
                        var books =  _searchManager.SearchBookByPublisher(publisher);

                        if (books.Count == 0)
                            Console.WriteLine($"\n {_fDash} There is no books by: {publisher}. {_fDash} \n");
                        else if (books.Count == 1)
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! There is {books.Count} books. {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }

                        Console.WriteLine($"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "fl":
                    {
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        Console.WriteLine($"\n {_fDash} Searching book by language {_fDash} \n" +
                                          $"\n Enter language:\n");
                        string? language = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(language))
                            throw new ArgumentException("Invalid publisher.");
                        
                        var books =  _searchManager.SearchBookByLanguage(language);

                        if (books.Count == 0)
                            Console.WriteLine($"\n {_fDash} There is no books in {language} here. {_fDash} \n");
                        else if (books.Count == 1)
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }
                        else
                        {
                            Console.WriteLine($"\n {_fDash} The book has been successfully found! There is {books.Count} books. {_fDash} \n");
                            foreach (var book in books) Console.WriteLine($"\n{book.ShowBook()}\n");
                        }

                        Console.WriteLine($"\n {_fDash} Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "rtn":
                    {
                        Console.WriteLine($"\n {_fDash} Returning to main menu. Press enter to continue... {_fDash} \n");
                        Console.ReadLine();
                        fActive = false;
                        break;
                    }
                    default:
                    {
                        Console.WriteLine($"\n {_fDash} Unknown operation. Press enter to try again... {_fDash} \n");
                        Console.ReadLine();
                        continue;
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"\n {_fDash} {ex.Message} Press enter to try again... {_fDash} \n");
                Console.ReadLine();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n {_fDash} {ex.Message} Press enter to try again... {_fDash} \n");
                Console.ReadLine();
            }
        }
    }
}