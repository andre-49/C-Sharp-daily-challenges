#nullable enable

using System;
using System.Collections.Generic;

public static class CollectionSearch
{
  public static T? FindFirst<T>(
      IEnumerable<T>? items,
      Func<T, bool>? predicate)
  {
    ArgumentNullException.ThrowIfNull(predicate);
    ArgumentNullException.ThrowIfNull(items);
    foreach (T item in items)
    {
      if (predicate(item)) return item;
    }
    return default;
  }
}