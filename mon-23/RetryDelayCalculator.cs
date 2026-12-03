using System;

public static class RetryDelayCalculator
{
  public static TimeSpan GetDelay(int attempt) => attempt switch
  {
    <= 0 => throw new ArgumentOutOfRangeException(),
    1 => TimeSpan.FromSeconds(1),
    >= 4 => TimeSpan.FromSeconds(8),
    _ => TimeSpan.FromSeconds((int)Math.Pow(2, (attempt - 1))),
  };
}