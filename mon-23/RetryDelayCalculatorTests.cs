using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;

public class RetryDelayCalculatorTests
{

  [Theory]
  [InlineData(1)]
  [InlineData(2)]
  [InlineData(3)]
  [InlineData(4)]
  [InlineData(5)]
  public void RetryDelayCalculator_ValidAttempts_ReturnCorrectly(int attempt)
  {

    var result = RetryDelayCalculator.GetDelay(attempt);

    switch (attempt)
    {
      case 5:
        Assert.Equal(TimeSpan.FromSeconds(8), result);
        break;
      default:
        Assert.Equal(TimeSpan.FromSeconds((int)Math.Pow(2, (attempt - 1))), result);
        break;
    }

  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public void RetryDelayCalculator_InvalidAttempts_ThrowOutOfRangeException(int attempt)
  {
    Assert.Throws<ArgumentOutOfRangeException>(() => RetryDelayCalculator.GetDelay(attempt));
  }

}