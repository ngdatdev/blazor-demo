using BookStore.Client.Models;

namespace BookStore.Client.Services;

public sealed class InMemoryBookService : IBookService
{
    private static readonly IReadOnlyList<Book> Books =
    [
        new(1, "Clean Code", "Robert C. Martin", 37.99m, "Programming", null),
        new(2, "The Pragmatic Programmer", "Andrew Hunt, David Thomas", 44.95m, "Programming", null),
        new(3, "Design Patterns", "Erich Gamma et al.", 49.99m, "Programming", null),
        new(4, "1984", "George Orwell", 9.99m, "Novel", null),
        new(5, "The Hobbit", "J.R.R. Tolkien", 14.99m, "Fantasy", null),
        new(6, "Sapiens", "Yuval Noah Harari", 22.50m, "History", null),
    ];

    // Simulates network latency until Step 8 replaces this service with a real API.
    private static readonly TimeSpan SimulatedLatency = TimeSpan.FromMilliseconds(600);

    public async Task<IReadOnlyList<Book>> GetAllAsync()
    {
        await Task.Delay(SimulatedLatency);
        return Books;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        await Task.Delay(SimulatedLatency);
        return Books.FirstOrDefault(b => b.Id == id);
    }

    public async Task<IReadOnlyList<Book>> GetRelatedAsync(Book book)
    {
        await Task.Delay(SimulatedLatency);
        return [.. Books.Where(b => b.Category == book.Category && b.Id != book.Id)];
    }
}