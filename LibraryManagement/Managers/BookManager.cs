using LibraryManagement.Models;

namespace LibraryManagement.Managers;

public class BookManager
{
    private Dictionary<int, Book> _dictionary;
    public BookManager(Dictionary<int, Book> dictionary)
    {
        _dictionary = dictionary;
    }

    public Book FindBookById(int id)
    {
        if (!_dictionary.ContainsKey(id))
            throw new ArgumentException($"Book with id {id} not found");
        return _dictionary[id];
    }
}