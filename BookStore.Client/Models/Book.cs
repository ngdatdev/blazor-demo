namespace BookStore.Client.Models;

public sealed record Book(
    int Id,
    string Title,
    string Author,
    decimal Price,
    string Category,
    string? CoverUrl);
