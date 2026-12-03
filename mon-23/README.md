# **Retry Delay Calculator**

15 minutes

Build from requirements

Today's challenge focuses on **loops, conditional logic, method parameters, validation, and** `TimeSpan`.

**Scenario**

An application communicates with an external service. Sometimes a request fails temporarily, so the application retries it after waiting for a certain amount of time.

To avoid sending too many requests too quickly, the application uses *exponential backoff*: each retry waits twice as long as the previous one, up to a maximum delay.

Your task is to implement `RetryDelayCalculator.GetDelay()`.

### **Starter code**

Create `RetryDelayCalculator.cs`:
```csharp
using System;

public static class RetryDelayCalculator
{
    public static TimeSpan GetDelay(int attempt)
    {
        // TODO: Implement the retry delay calculation.

        return TimeSpan.Zero;
    }
}
```

### **Requirements**

1. The first attempt must have a delay of 1 second.
2. Each subsequent attempt must double the previous delay.
3. The maximum delay must be 8 seconds.
4. An attempt number must start at `1`. If `attempt` is less than `1`, throw `ArgumentOutOfRangeException`.
5. Return the calculated delay as a `TimeSpan`.

### **Acceptance checks**
| Attempt | Expected delay |
| --- | --- |
| 1 | 1 second |
| 2 | 2 seconds |
| 3 | 4 seconds |
| 4 | 8 seconds |
| 5 or greater | 8 seconds |
| 0 or -1 | Throws `ArgumentOutOfRangeException` |

### **Testing requirement**

Use **xUnit**  to write at least:

- One parameterized test covering attempts 1 through 5.
- One test verifying that invalid attempt numbers throw `ArgumentOutOfRangeException`.