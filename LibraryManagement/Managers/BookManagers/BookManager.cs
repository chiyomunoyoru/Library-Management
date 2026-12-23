using LibraryManagement.Models;

namespace LibraryManagement.Managers.BookManagers;

public class BookManager
{
    private Dictionary<int, Book> _dictionary;
    private readonly BookSearchManager _searchManager;
    public BookManager(Dictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
        _searchManager = new BookSearchManager(_dictionary);
    }

    public void AddBook(Book book)
    {
        if (_dictionary.ContainsKey(book.Id))
            throw new ArgumentException($"Book with id {book.Id} is already added");
        _dictionary.Add(book.Id, book);
    }

    // Update methods | Id
    
    public void RemoveBookById(int id)
    {
        _searchManager.SearchBookById(id);
        _dictionary.Remove(id);
    }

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