public static class CalendarHelper
{
  public static int GetDaysInMonth(int month, int year)
  {
    if (month < 1 || month > 12)
      throw new ArgumentOutOfRangeException(nameof(month), month, "Month must be between 1 and 12.");
    ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
    bool isLeapYear = year switch
    {
      _ when year % 400 == 0 => true,
      _ when year % 100 == 0 => false,
      _ when year % 4 == 0 => true,
      _ => false
    };

    int[] longMonths = [1, 3, 5, 7, 8, 10, 12];
    int[] shortMonths = [4, 6, 9, 11];
    if (longMonths.Contains(month)) return 31;
    if (shortMonths.Contains(month)) return 30;
    if (isLeapYear) return 29;
    return 28;

  }
}