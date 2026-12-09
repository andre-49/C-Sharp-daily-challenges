# **Temperature Alert System**

15 minutes

Make the tests pass

Today's challenge focuses on **delegates, events, and event subscription**. It introduces a practical use of the `Action<T>` delegate and the `event` keyword.

**Scenario**

You are developing a temperature monitoring system for a server room. When the temperature exceeds a configured threshold, the system must notify all registered listeners.

Your task is to implement `TemperatureMonitor.RecordTemperature` so that all supplied tests pass.

### **Starter code**

Create `TemperatureMonitor.cs`:
```csharp
#nullable enable

using System;

public class TemperatureMonitor
{
    private readonly int _threshold;

    public event Action<int>? ThresholdExceeded;

    public TemperatureMonitor(int threshold)
    {
        _threshold = threshold;
    }

    public void RecordTemperature(int temperature)
    {
        // TODO: Implement the event notification logic.
    }
}
```

### **Requirements**

1. The monitor receives its temperature threshold through its constructor.
2. When a recorded temperature is strictly greater than the threshold, raise the `ThresholdExceeded` event.
3. Pass the actual recorded temperature to all event subscribers.
4. Do not raise the event when the temperature is equal to or below the threshold.
5. Recording a temperature must work even when no subscribers have registered.

### **Provided tests**

**Testing framework: xUnit**
Create TemperatureMonitorTests.cs:
```C#
using System.Collections.Generic;
using Xunit;

public class TemperatureMonitorTests
{
    [Fact]
    public void RecordTemperature_AboveThreshold_ShouldRaiseEvent()
    {
        var monitor = new TemperatureMonitor(30);
        int receivedTemperature = 0;

        monitor.ThresholdExceeded += temperature =>
        {
            receivedTemperature = temperature;
        };

        monitor.RecordTemperature(35);

        Assert.Equal(35, receivedTemperature);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(25)]
    public void RecordTemperature_AtOrBelowThreshold_ShouldNotRaiseEvent(
        int temperature)
    {
        var monitor = new TemperatureMonitor(30);
        bool eventRaised = false;

        monitor.ThresholdExceeded += _ =>
        {
            eventRaised = true;
        };

        monitor.RecordTemperature(temperature);

        Assert.False(eventRaised);
    }

    [Fact]
    public void RecordTemperature_MultipleReadings_ShouldNotifyForEachExceededReading()
    {
        var monitor = new TemperatureMonitor(30);
        var receivedTemperatures = new List<int>();

        monitor.ThresholdExceeded += receivedTemperatures.Add;

        monitor.RecordTemperature(31);
        monitor.RecordTemperature(35);
        monitor.RecordTemperature(28);

        Assert.Equal(new[] { 31, 35 }, receivedTemperatures);
    }

    [Fact]
    public void RecordTemperature_MultipleSubscribers_ShouldNotifyAll()
    {
        var monitor = new TemperatureMonitor(30);

        int firstSubscriber = 0;
        int secondSubscriber = 0;

        monitor.ThresholdExceeded += temperature =>
        {
            firstSubscriber = temperature;
        };

        monitor.ThresholdExceeded += temperature =>
        {
            secondSubscriber = temperature;
        };

        monitor.RecordTemperature(40);

        Assert.Equal(40, firstSubscriber);
        Assert.Equal(40, secondSubscriber);
    }

    [Fact]
    public void RecordTemperature_NoSubscribers_ShouldNotThrow()
    {
        var monitor = new TemperatureMonitor(30);

        var exception = Record.Exception(
            () => monitor.RecordTemperature(40)
        );

        Assert.Null(exception);
    }
}
```
Your objective: Implement the missing method without modifying the tests.
