namespace LibraryManagement.Models;

public class Book
{
    private int _id;
    public int Id
    {
        get => _id;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Book ID cannot be negative or null.", nameof(value));
            _id = value;
        }
    }
    
    private string _title;
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book Title cannot be empty.", nameof(value));
            _title = value;
        }
    }

    private string _author;
    public string Author
    {
        get => _author;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book Author cannot be empty.", nameof(value));
            _author = value;
        }
    }
    
    private string _publisher;
    public string Publisher
    {
        get => _publisher;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book Publisher cannot be empty.", nameof(value));
            _publisher = value;
        }
    }

    private string _genre;
    public string Genre
    {
        get => _genre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book Genre cannot be empty.", nameof(value));
            _genre = value;
        }
    }

    private string _description;
    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book Description cannot be empty.", nameof(value));
            _description = value;
        }
    }

    private DateOnly _releasedate;
    public DateOnly ReleaseDate
    {
        get => _releasedate;
        set
        {
            if (value == default)
                throw new ArgumentException("book release date cannot be empty.", nameof(value));
            _releasedate = value;
        }
    }

    private string _language;
    public string Language
    {
        get => _language;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Book language cannot be empty.", nameof(value));
            _language = value;
        }
    }

    private decimal _rating;
    public decimal Rating
    {
        get => _rating;
        set
        {
            if (value < 1 || value > 5)
                throw new ArgumentOutOfRangeException(nameof(value), "\n Rating value out of range!\n");
            _rating = value;
        }
    }
    
    
    public Book(int id,
        string title,
        string author,
        string publisher,
        string description,
        string genre,
        decimal rating,
        DateOnly releasedate,
        string language)
    {
        Id = id;
        Title = title;
        Author = author;
        Publisher = publisher;
        Description = description;
        Genre = genre;
        Rating = rating;
        ReleaseDate = releasedate;
        Language = language;
    }

    public string ShowBook()
    {
        return $"Title: {Title}.\n" +
               $"Author: {Author}.\n" +
               $"Publisher: {Publisher}.\n" +
               $"Description: {Description}\n" +
               $"Genre: {Genre}.\n" +
               $"Rating: {Rating}\n" +
               $"Release date: {ReleaseDate}\n" +
               $"Language: {Language}\n";
    }
}