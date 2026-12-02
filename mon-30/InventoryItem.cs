public class InventoryItem
{
  public int Stock { get; private set; }

  public InventoryItem(int initialStock)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(initialStock, 0);
    Stock = initialStock;
  }

  public void Restock(int quantity)
  {
    ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
    Stock += quantity;
  }

  public bool TryRemoveStock(int quantity)
  {
    if (quantity <= 0) return false;
    if (quantity > Stock) return false;
    Stock -= quantity; return true;
  }
}