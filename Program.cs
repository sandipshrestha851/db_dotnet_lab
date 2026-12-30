using LibraryDatabase.Data;
using LibraryDatabase.Models;
using Microsoft.EntityFrameworkCore;

const string connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlServer(connectionString)
    .Options;

using var db = new LibraryDbContext(options);
db.Database.Migrate();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Library Database ===");
    Console.WriteLine("1. Add author");
    Console.WriteLine("2. Add book");
    Console.WriteLine("3. List books");
    Console.WriteLine("4. Update book");
    Console.WriteLine("5. Delete book");
    Console.WriteLine("6. Count books by author");
    Console.WriteLine("7. List all authors and their books");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            AddAuthor();
            break;
        case "2":
            AddBook();
            break;
        case "3":
            ListBooks();
            break;
        case "4":
            UpdateBook();
            break;
        case "5":
            DeleteBook();
            break;
        case "6":
            CountBooksByAuthor();
            break;
        case "7":
            ListAuthorsWithBooks();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

void AddAuthor()
{
    var name = ReadRequiredText("Author name: ");
    db.Authors.Add(new Author { Name = name });
    db.SaveChanges();
    Console.WriteLine("Author added.");
}

void AddBook()
{
    var authors = db.Authors.AsNoTracking().OrderBy(author => author.Name).ToList();
    if (authors.Count == 0)
    {
        Console.WriteLine("Add an author before adding a book.");
        return;
    }

    DisplayAuthors(authors);
    var authorId = ReadInt("Author ID: ");
    if (!authors.Any(author => author.Id == authorId))
    {
        Console.WriteLine("Author not found.");
        return;
    }

    var book = new Book
    {
        Title = ReadRequiredText("Book title: "),
        PublishedYear = ReadInt("Published year: "),
        AuthorId = authorId
    };

    db.Books.Add(book);
    db.SaveChanges();
    Console.WriteLine("Book added.");
}

void ListBooks()
{
    var books = db.Books
        .AsNoTracking()
        .Include(book => book.Author)
        .OrderBy(book => book.Title)
        .ToList();

    if (books.Count == 0)
    {
        Console.WriteLine("No books found.");
        return;
    }

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Id}: {book.Title} ({book.PublishedYear}) - {book.Author.Name}");
    }
}

void UpdateBook()
{
    ListBooks();
    var bookId = ReadInt("Book ID to update: ");
    var book = db.Books.Find(bookId);
    if (book is null)
    {
        Console.WriteLine("Book not found.");
        return;
    }

    book.Title = ReadRequiredText("New title: ");
    book.PublishedYear = ReadInt("New published year: ");

    var authors = db.Authors.AsNoTracking().OrderBy(author => author.Name).ToList();
    DisplayAuthors(authors);
    var authorId = ReadInt("New author ID: ");
    if (!authors.Any(author => author.Id == authorId))
    {
        Console.WriteLine("Author not found. Update cancelled.");
        return;
    }

    book.AuthorId = authorId;
    db.SaveChanges();
    Console.WriteLine("Book updated.");
}

void DeleteBook()
{
    ListBooks();
    var bookId = ReadInt("Book ID to delete: ");
    var book = db.Books.Find(bookId);
    if (book is null)
    {
        Console.WriteLine("Book not found.");
        return;
    }

    db.Books.Remove(book);
    db.SaveChanges();
    Console.WriteLine("Book deleted.");
}

void CountBooksByAuthor()
{
    var authorBookCounts = db.Authors
        .AsNoTracking()
        .OrderBy(author => author.Name)
        .Select(author => new
        {
            author.Name,
            BookCount = author.Books.Count
        })
        .ToList();

    foreach (var author in authorBookCounts)
    {
        Console.WriteLine($"{author.Name}: {author.BookCount} book(s)");
    }
}

void ListAuthorsWithBooks()
{
    var authors = db.Authors
        .AsNoTracking()
        .Include(author => author.Books)
        .OrderBy(author => author.Name)
        .ToList();

    foreach (var author in authors)
    {
        Console.WriteLine($"{author.Name}:");
        if (author.Books.Count == 0)
        {
            Console.WriteLine("  No books");
            continue;
        }

        foreach (var book in author.Books.OrderBy(book => book.Title))
        {
            Console.WriteLine($"  - {book.Title} ({book.PublishedYear})");
        }
    }
}

void DisplayAuthors(IEnumerable<Author> authors)
{
    foreach (var author in authors)
    {
        Console.WriteLine($"{author.Id}: {author.Name}");
    }
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value))
        {
            return value;
        }

        Console.WriteLine("Enter a valid number.");
    }
}

string ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("This value is required.");
    }
}
