using LibraryManagement.Managers.BookManagers;

namespace LibraryManagement.UI.ConsoleUIs;

public class UpdateBookUi
{
    private readonly string _uDash = new ('-', 10);

    private readonly BookManager _manager;
    public UpdateBookUi(BookManager manager)
    {
        _manager = manager;
    }

    private void UpdatetingValue(string value)
    {
        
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
                              $"\n ud - Update description." +
                              $"\n ug - Update genre." +
                              $"\n ur - Update rating." +
                              $"\n urd - Update release date." +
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
                        Console.WriteLine(
                            $"\n {_uDash} Updated book title successfully! Press enter to continue... {_uDash} \n");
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
                        Console.WriteLine(
                            $"\n {_uDash} Updated book author successfully! Press enter to continue... {_uDash} \n");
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
                        Console.WriteLine(
                            $"\n {_uDash} Book publisher updated successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "ud":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating description {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid id. {_uDash} \n");
                        Console.WriteLine("\n Enter new description: \n");
                        string? uDesc = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(uDesc))
                            throw new ArgumentException($"\n {_uDash} Invalid description. {_uDash} \n");

                        _manager.UpdateBookDescById(id, uDesc);
                        Console.WriteLine(
                            $"\n {_uDash} Book description updated successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "ug":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating genre {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid id. {_uDash} \n");
                        Console.WriteLine("\n Enter new genre: \n");
                        string? uGenre = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(uGenre))
                            throw new ArgumentException($"\n {_uDash} Invalid description. {_uDash} \n");

                        _manager.UpdateBookGenreById(id, uGenre);
                        Console.WriteLine(
                            $"\n {_uDash} Book genre updated successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "ur":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating rating {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid id. {_uDash} \n");
                        Console.WriteLine("\n Enter new rating (from 1 to 5): \n");
                        if (decimal.TryParse(Console.ReadLine(), out decimal uRating))
                            throw new ArgumentException($"\n {_uDash} Invalid rating. {_uDash} \n");

                        _manager.UpdateBookRatingById(id, uRating);
                        Console.WriteLine(
                            $"\n {_uDash} Book rating updated successfully! Press enter to continue... {_uDash} \n");
                        Console.ReadLine();
                        break;
                    }
                    case "urd":
                    {
                        Console.Clear();
                        Console.WriteLine($"\n {_uDash} Updating release date {_uDash} \n" +
                                          $"\n Enter id: \n");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                            throw new ArgumentException($"\n {_uDash} Invalid id. {_uDash} \n");
                        
                        break;
                    }
                    case "rtn":
                    {
                        Console.WriteLine(
                            $"\n {_uDash} Returning to management menu. Press enter to continue...{_uDash} \n");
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
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"{ex.Message}\n Press enter to continue... \n");
                Console.ReadLine();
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