using System;

public static class NumberStatistics
{
  public static int? FindSecondLargest(int[] numbers)
  {
     ArgumentNullException.ThrowIfNull(numbers);

        int? largest = null;
        int? secondLargest = null;

        foreach (int number in numbers)
        {
            if (largest is null || number > largest.Value)
            {
                secondLargest = largest;
                largest = number;
            }
            else if (number < largest.Value &&
                     (secondLargest is null || number > secondLargest.Value))
            {
                secondLargest = number;
            }
        }

        return secondLargest;
  }
}