using LibraryManagement.Models;
using LibraryManagement.UI;

class Program
{
    static void Main(string[] args)
    {
        Book book = new Book(1, "Dauni", "Eblani", "Huesosi", "Ebanutie", "Huita", 4.5m, new DateOnly(2022, 5, 17));
        Console.WriteLine(book.ShowBook());
        Console.ReadLine();
    }
}