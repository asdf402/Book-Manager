using System.Diagnostics.CodeAnalysis;

namespace BookManager.Models;

/// <summary>
/// Represents a book entity
/// </summary>
public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Author { get; set; } = string.Empty;
    public string? ISBN { get; set; } = string.Empty;
    public int? PublicationYear { get; set; }

    public Book()
    {
    }

    [SetsRequiredMembers]
    public Book(string title, string author, string isbn, int publicationYear, int id = 0)
    {
        Id = id;
        Title = title;
        Author = author;
        ISBN = isbn;
        PublicationYear = publicationYear;
    }
}
