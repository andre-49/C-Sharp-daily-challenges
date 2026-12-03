using System;

public static class RetryDelayCalculator
{
  private const int MaxDelaySeconds = 8;
  public static TimeSpan GetDelay(int attempt) => attempt switch
  {
    <= 0 => throw new ArgumentOutOfRangeException(nameof(attempt), attempt, "Attempt must be at at least 1"),
    1 => TimeSpan.FromSeconds(1),
    >= 4 => TimeSpan.FromSeconds(MaxDelaySeconds),
    _ => TimeSpan.FromSeconds((int)Math.Pow(2, (attempt - 1))),
  };
}