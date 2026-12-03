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
    return month switch
    {
      1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
      4 or 6 or 9 or 11 => 30,
      2 => isLeapYear ? 29 : 28
    };
  }
}