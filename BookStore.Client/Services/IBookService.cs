using BookStore.Client.Models;

namespace BookStore.Client.Services;

public interface IBookService
{
    Task<IReadOnlyList<Book>> GetAllAsync();

    Task<Book?> GetByIdAsync(int id);

    Task<IReadOnlyList<Book>> GetRelatedAsync(Book book);
}