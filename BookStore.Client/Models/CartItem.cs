namespace BookStore.Client.Models;

public sealed record CartItem(Book Book, int Quantity)
{
    public decimal Subtotal => Book.Price * Quantity;
}