namespace LibraryManagement.Managers;

using LibraryManagement.Models;

public class BookSearchManager
{
    private readonly IReadOnlyDictionary<int, Book> _dictionary;
    public BookSearchManager(IReadOnlyDictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
    }
    
    private static void DoesntContainId(int id)
    {
        throw new KeyNotFoundException($"Book with id {id} not found");
    }

    private static void DoesntContainTitle(string title)
    {
        throw new KeyNotFoundException($"Book with title {title} not found");
    }

    private static void DoesntContainGenre(string genre)
    {
        throw new KeyNotFoundException($"Book with genre {genre} not found");
    }
    
    // Searching

    public Book SearchBookById(int id)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        return _dictionary[id];
    }

    public List<Book> SearchBookByTitle(string title)
    {
        List<Book> books = new List<Book>();
        
        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase)) books.Add(book);
            {
                books.Add(book);
            }
        }
        
        return books;
    }

    public List<Book> SearchBookByGenre(string genre)
    {
        List<Book> books = new List<Book>();

        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Genre, genre, StringComparison.OrdinalIgnoreCase)) books.Add(book);
        }

        return books;
    }

    public List<Book> SearchBookByAuthor(string author)
    {
        List<Book> books = new List<Book>();

        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Author, author, StringComparison.OrdinalIgnoreCase)) books.Add(book);
        }
        
        return books;
    }

    public List<Book> SearchBookByPublisher(string publisher)
    {
        List<Book> books = new List<Book>();

        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Publisher, publisher, StringComparison.OrdinalIgnoreCase)) books.Add(book);
        }
        
        return books;
    }
}