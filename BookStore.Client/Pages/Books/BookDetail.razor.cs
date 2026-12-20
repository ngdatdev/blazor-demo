using System.Globalization;
using Microsoft.AspNetCore.Components;
using BookStore.Client.Models;
using BookStore.Client.Services;
using BookStore.Client.State;

namespace BookStore.Client.Pages.Books;

public partial class BookDetail(IBookService bookService, CartState cart)
{
    [Parameter]
    public int Id { get; set; }

    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    private Book? _book;
    private IReadOnlyList<Book> _relatedBooks = [];
    private bool _isLoading = true;

    private string PageTitleText => _book?.Title ?? (_isLoading ? "Loading" : "Book not found");

    // Known bug, fixed in Step 4: /books/1 -> /books/2 reuses this instance, so this does not run again.
    protected override async Task OnInitializedAsync()
    {
        _book = await bookService.GetByIdAsync(Id);

        if (_book is not null)
        {
            _relatedBooks = await bookService.GetRelatedAsync(_book);
        }

        _isLoading = false;
    }
}