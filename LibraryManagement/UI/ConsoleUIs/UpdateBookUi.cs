using LibraryManagement.Managers.BookManagers;

namespace LibraryManagement.UI.ConsoleUIs;

public class UpdateBookUi
{
    private readonly string _uDash = new string('-', 10);

    private readonly BookManager _manager;
    public UpdateBookUi(BookManager manager)
    {
        _manager = manager;
    }

    public void Run()
    {
        bool uActive = true;

        while (uActive)
        {
            Console.Clear();
            Console.WriteLine($"\n {_uDash} Updating the book {_uDash} \n" +
                              $"\n Choose the option \n" +
                              $"\n ut - Update title." +
                              $"\n ua - Update author." +
                              $"\n up - Update publisher." +
                              $"\n\n rtn - Return to management menu. \n");

            string? userInput = Console.ReadLine();

            try
            {
                switch (userInput)
                {
                    case "ut":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating title {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid Id. {_uDash} \n");
                        Console.WriteLine("\n Set new title: \n");
                        string? uTitle = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(uTitle))
                            throw new ArgumentException($"\n {_uDash} Invalid title. {_uDash} \n");

                        _manager.UpdateBookTitleById(id, uTitle.Trim());
                        Console.WriteLine($"\n {_uDash} Updated book title successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "ua":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating author {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid Id. {_uDash} \n");
                        Console.WriteLine($"\n Set new author: \n");
                        string? uAuthor = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(uAuthor))
                            throw new ArgumentException($"\n {_uDash} Invalid author. {_uDash} \n");
                        
                        _manager.UpdateBookAuthorById(id, uAuthor.Trim());
                        Console.WriteLine($"\n {_uDash} Updated book author successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "up":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating publisher {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid Id. {_uDash} \n");
                        Console.WriteLine("\n Enter new publisher: \n");
                        string? uPublisher = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(uPublisher))
                            throw new ArgumentException($"\n {_uDash} Invalid publisher. {_uDash} \n");
                        
                        _manager.UpdateBookPublisherById(id, uPublisher);
                        Console.WriteLine($"\n {_uDash} Book publisher updated successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "rtn":
                    {
                        Console.WriteLine($"\n {_uDash} Returning to management menu. Press enter to continue...{_uDash} \n");
                        Console.ReadLine();
                        uActive = false;
                        break;
                    }
                    default:
                    {
                        Console.WriteLine($"\n {_uDash} Unknown operation. Press enter to try again... {_uDash} \n");
                        Console.ReadLine();
                        continue;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"{ex.Message}\n Press enter to continue... \n");
                Console.ReadLine();
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"{ex.Message}\n Press enter to continue...\n");
                Console.ReadLine();
            }
        }
    }
}