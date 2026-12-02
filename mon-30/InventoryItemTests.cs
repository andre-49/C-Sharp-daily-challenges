using System;
using System.IO.Pipelines;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using Xunit;

public class InventoryItemTests
{

  private InventoryItem item = new(10);
  [Fact]
  public void InventoryItem_CreateValidItem()
  {
    var result = item.Stock;

    Assert.Equal(10, result);
  }

  [Fact]
  public void InventoryItem_Restock_Works()
  {
    item.Restock(5);

    var result = item.Stock;

    Assert.Equal(15, result);
  }

  [Theory]
  [InlineData(4, true, 6)]
  [InlineData(15, false, 10)]
  [InlineData(0, false, 10)]
  [InlineData(-2, false, 10)]
  public void InventoryItem_RemoveStock(int removeQuant, bool works, int finalStock)
  {
    var result = item.TryRemoveStock(removeQuant);

    Assert.Equal(works, result);
    Assert.Equal(finalStock, item.Stock);
  }
}