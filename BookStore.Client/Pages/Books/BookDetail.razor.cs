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
    private int? _loadedId;

    private string PageTitleText => _book?.Title ?? (_isLoading ? "Loading" : "Book not found");

    protected override async Task OnParametersSetAsync()
    {
        if (_loadedId == Id)
        {
            return;
        }

        var requestedId = Id;
        _loadedId = requestedId;
        _isLoading = true;
        _book = null;
        _relatedBooks = [];

        var book = await bookService.GetByIdAsync(requestedId);
        IReadOnlyList<Book> relatedBooks = book is null ? [] : await bookService.GetRelatedAsync(book);

        // A newer Id arrived while we were waiting; that call will show its own result.
        if (requestedId != Id)
        {
            return;
        }

        _book = book;
        _relatedBooks = relatedBooks;
        _isLoading = false;
    }
}