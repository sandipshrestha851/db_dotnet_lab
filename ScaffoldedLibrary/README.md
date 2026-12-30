# Exercise 5: Scaffolding comparison

This project was generated from the existing `LibraryDb` SQL Server LocalDB database using EF Core 10.

## Scaffold command

```powershell
dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --context LibraryScaffoldedContext --context-dir Data --output-dir Models --no-onconfiguring --table Authors --table Books
```

## Comparison

| Code First project | Scaffolded project |
| --- | --- |
| `Models/Author.cs` and `Models/Book.cs` were written manually. | `Models/Author.cs` and `Models/Book.cs` were generated from database tables. |
| `Data/LibraryDbContext.cs` defines the schema with `OnModelCreating`. | `Data/LibraryScaffoldedContext.cs` reflects the existing database schema. |
| `required string` expresses required values in C#. | Scaffolded non-nullable strings use `= null!` because nullability is inferred from the database. |
| The model can create or change the database through migrations. | The database already exists; scaffolding reads its current structure. |
| The namespace is `LibraryDatabase`. | The namespace is `ScaffoldedLibrary`. |

Both projects represent the same `Authors` and `Books` tables and the same one-to-many relationship. The important difference is the direction of development: Code First starts with C# classes, while scaffolding starts with an existing database.
