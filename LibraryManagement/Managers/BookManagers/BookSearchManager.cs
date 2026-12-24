using LibraryManagement.Models;

namespace LibraryManagement.Managers.BookManagers;

public class BookSearchManager
{
    private readonly IReadOnlyDictionary<int, Book> _dictionary;
    public BookSearchManager(IReadOnlyDictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
    }
    
    // Searching

    public Book SearchBookById(int id)
    {
        if (_dictionary.Count == 0)
            throw new ArgumentException("\n Library is empty. \n");
        
        if (!_dictionary.TryGetValue(id, out Book? book))
            throw new KeyNotFoundException($"Book with id {id} was not found!");
        return book;
    }

    public List<Book> SearchBookByTitle(string title)
    {
        List<Book> books = new List<Book>();
        
        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase)) books.Add(book);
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

    public List<Book> SearchBookByLanguage(string language)
    {
        List<Book> books = new List<Book>();

        foreach (var book in _dictionary.Values)
        {
            if (string.Equals(book.Language, language, StringComparison.OrdinalIgnoreCase)) books.Add(book);
        }

        return books;
    }
}