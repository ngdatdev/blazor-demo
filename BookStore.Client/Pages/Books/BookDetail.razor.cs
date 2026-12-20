using System.Globalization;
using BookStore.Client.Models;
using Microsoft.AspNetCore.Components;

namespace BookStore.Client.Pages.Books;

public partial class BookDetail
{
    [Parameter]
    public int Id { get; set; }

    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    private readonly List<Book> _books =
    [
        new(1, "Clean Code", "Robert C. Martin", 37.99m, "Programming", null),
        new(2, "The Pragmatic Programmer", "Andrew Hunt, David Thomas", 44.95m, "Programming", null),
        new(3, "Design Patterns", "Erich Gamma et al.", 49.99m, "Programming", null),
        new(4, "1984", "George Orwell", 9.99m, "Novel", null),
        new(5, "The Hobbit", "J.R.R. Tolkien", 14.99m, "Fantasy", null),
        new(6, "Sapiens", "Yuval Noah Harari", 22.50m, "History", null),
    ];

    private Book? _book;

    private IReadOnlyList<Book> RelatedBooks => _book is null
        ? []
        : [.. _books.Where(b => b.Category == _book.Category && b.Id != _book.Id)];

    protected override void OnInitialized()
    {
        _book = _books.FirstOrDefault(b => b.Id == Id);
    }
}