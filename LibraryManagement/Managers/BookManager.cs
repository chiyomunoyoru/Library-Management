using LibraryManagement.Models;

namespace LibraryManagement.Managers;

public class BookManager
{
    
    private static void DoesntContainId(int id)
    {
        throw new ArgumentException($"Book with id {id} not found");
    }
    
    private Dictionary<int, Book> _dictionary;
    public BookManager(Dictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
    }

    public Book FindBookById(int id)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        return _dictionary[id];
    }

    public void AddBook(Book book)
    {
        if (_dictionary.ContainsKey(book.Id))
            throw new ArgumentException($"Book with id {book.Id} is already added");
        _dictionary.Add(book.Id, book);
    }

    // Update methods | by Id
    
    public void RemoveBookById(int id)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary.Remove(id);
    }

    public void UpdateBookTitleById(int id, string uTitle)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Title = uTitle;
    }

    public void UpdateBookAuthorById(int id, string uAuthor)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Author = uAuthor;
    }

    public void UpdateBookPublisherById(int id, string uPublisher)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Publisher = uPublisher;
    }

    public void UpdateBookDescById(int id, string uDescription)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Description = uDescription;
    }

    public void UpdateBookGenreById(int id, string uGenre)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Genre = uGenre;
    }

    public void UpdateBookRatingById(int id, decimal uRating)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].Rating = uRating;
    }

    public void UpdateBookReleaseDateById(int id, DateOnly uDate)
    {
        if (!_dictionary.ContainsKey(id)) DoesntContainId(id);
        _dictionary[id].ReleaseDate = uDate;
    }
}