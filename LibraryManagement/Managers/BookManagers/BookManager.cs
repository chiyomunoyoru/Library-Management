using LibraryManagement.Models;

namespace LibraryManagement.Managers.BookManagers;

public class BookManager
{
    private readonly Dictionary<int, Book> _dictionary;
    private readonly BookSearchManager _searchManager;
    public BookManager(Dictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
        _searchManager = new BookSearchManager(_dictionary);
    }

    public void AddBook(Book book)
    {
        if (!_dictionary.TryAdd(book.Id, book))
            throw new  ArgumentException($"Book with id {book.Id} already exists.",  nameof(book));
    }
    
    public void RemoveBookById(int id)
    {
        _searchManager.SearchBookById(id);
        _dictionary.Remove(id);
    }

    public IEnumerable<Book> ShowBooks()
    {
        return _dictionary.Values;
    }
    
    // Update methods | Id

    public void UpdateBookTitleById(int id, string uTitle)
    {
        _searchManager.SearchBookById(id).Title = uTitle;
    }

    public void UpdateBookAuthorById(int id, string uAuthor)
    {
        _searchManager.SearchBookById(id).Author = uAuthor;
    }

    public void UpdateBookPublisherById(int id, string uPublisher)
    {
        _searchManager.SearchBookById(id).Publisher = uPublisher;
    }

    public void UpdateBookDescById(int id, string uDescription)
    {
        _searchManager.SearchBookById(id).Description = uDescription;
    }

    public void UpdateBookGenreById(int id, string uGenre)
    {
        _searchManager.SearchBookById(id).Genre = uGenre;
    }

    public void UpdateBookRatingById(int id, decimal uRating)
    {
        _searchManager.SearchBookById(id).Rating = uRating;
    }

    public void UpdateBookReleaseDateById(int id, DateOnly uDate)
    {
        _searchManager.SearchBookById(id).ReleaseDate = uDate;
    }
}