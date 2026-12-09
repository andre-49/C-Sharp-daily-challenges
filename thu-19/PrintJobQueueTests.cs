using System;
using System.Diagnostics;
using System.Reflection;
using Xunit;

public class PrintJobQueueTests
{
  PrintJobQueue _printJobQueue = new();

  [Fact]
  public void PrintJobQueue_ProcessJobsInFIFO()
  {
    _printJobQueue.AddJob("first");
    _printJobQueue.AddJob("second");

    _printJobQueue.ProcessNext();

    Assert.Equal(_printJobQueue.ProcessNext(), "second");

  }

  [Fact]
  public void PrintJobQueue_ProcessEmptyQueue_ShouldReturnNull()
  {
    Assert.Null(_printJobQueue.ProcessNext());
  }

  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  [Theory]
  public void PrintJobQueue_ShouldRejectInvalidNames(string? invalidString)
  {
    Assert.Throws<ArgumentException>(() => _printJobQueue.AddJob(invalidString));
  }
}