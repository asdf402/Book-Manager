using BookManager.Models;

namespace BookManager.Repository;

/// <summary>
/// In-memory repository for managing Book objects
/// </summary>
public class BookRepository
{
    private readonly List<Book> _books = [];
    private int _nextId = 1;

    public BookRepository()
    {
        // Seed with some sample data
        AddBook(new Book() { Title = "Expert C#"});
        AddBook(new Book("Professional C# and .NET 2021 Edition", "Christian Nagel", "978-1119797203", 2022));
        AddBook(new Book("Pragmatic Microservices with C# and Azure", "Christian Nagel", "978-1835088296", 2024));
    }

    public IEnumerable<Book> GetAllBooks()
    {
        return [.. _books];
    }

    public Book? GetBookById(int id)
    {
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public void AddBook(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
    }

    public bool UpdateBook(Book book)
    {
        var existingBook = GetBookById(book.Id);
        if (existingBook == null)
            return false;

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.ISBN = book.ISBN;
        existingBook.PublicationYear = book.PublicationYear;
        return true;
    }

    public bool DeleteBook(int id)
    {
        var book = GetBookById(id);
        if (book == null)
            return false;

        _books.Remove(book);
        return true;
    }
}
