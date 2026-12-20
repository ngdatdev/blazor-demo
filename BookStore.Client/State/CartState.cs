using BookStore.Client.Models;

namespace BookStore.Client.State;

public sealed class CartState
{
    private readonly List<CartItem> _items = [];

    public IReadOnlyList<CartItem> Items => _items;
    public int TotalItems => _items.Sum(i => i.Quantity);
    public decimal TotalPrice => _items.Sum(i => i.Subtotal);

    public event Action? Changed;

    public void Add(Book book)
    {
        var index = _items.FindIndex(i => i.Book.Id == book.Id);

        if (index >= 0)
        {
            _items[index] = _items[index] with { Quantity = _items[index].Quantity + 1 };
        }
        else
        {
            _items.Add(new CartItem(book, 1));
        }

        NotifyChanged();
    }

    public void SetQuantity(int bookId, int quantity)
    {
        var index = _items.FindIndex(i => i.Book.Id == bookId);
        if (index < 0)
        {
            return;
        }

        if (quantity <= 0)
        {
            _items.RemoveAt(index);
        }
        else
        {
            _items[index] = _items[index] with { Quantity = quantity };
        }

        NotifyChanged();
    }

    public void Remove(int bookId)
    {
        if (_items.RemoveAll(i => i.Book.Id == bookId) > 0)
        {
            NotifyChanged();
        }
    }

    public void Clear()
    {
        if (_items.Count == 0)
        {
            return;
        }

        _items.Clear();
        NotifyChanged();
    }

    private void NotifyChanged() => Changed?.Invoke();
}