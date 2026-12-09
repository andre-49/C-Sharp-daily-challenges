using System;
using System.Reflection;
using Microsoft.VisualBasic;
using Xunit;

public class CalendarHelperTests
{
  [Theory]
  [InlineData(1, 2025, 31)]
  [InlineData(4, 2025, 30)]
  [InlineData(2, 2025, 28)]
  [InlineData(2, 2024, 29)]
  [InlineData(2, 1900, 28)]
  [InlineData(2, 2000, 29)]
  public void CalendarHelper_ValidDates_ReturnCorrectDays(int month, int year, int expected)
  {
    var result = CalendarHelper.GetDaysInMonth(month, year);

    Assert.Equal(expected, result);
  }

  [Theory]
  [InlineData(0, 1900)]
  [InlineData(13, 1900)]
  [InlineData(8, 0)]
  public void CalendarHelper_InvalidEntries_ThrowArgumentOutOfRange(int month, int year)
  {
    Assert.Throws<ArgumentOutOfRangeException>(() => CalendarHelper.GetDaysInMonth(month, year));
  }
}