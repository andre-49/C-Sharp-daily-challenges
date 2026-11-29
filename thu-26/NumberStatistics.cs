using System;

public static class NumberStatistics
{
  public static int? FindSecondLargest(int[] numbers)
  {
    ArgumentNullException.ThrowIfNull(numbers);
    if (numbers.Length < 2 || (numbers.Length == 2 && numbers[0] == numbers[1]))
      return null;
    int largest = numbers[0];
    int? second = null;
    for (int i = 1; i < numbers.Length; i++)
    {
      if (numbers[i] > largest) largest = numbers[i];
    }
    for (int i = 1; i < numbers.Length; i++)
    {
      if (second is null)
      {
        if (numbers[i] != largest) second = numbers[i];
      }
      if (numbers[i] > second) second = numbers[i];
    }
    return second;
  }
}