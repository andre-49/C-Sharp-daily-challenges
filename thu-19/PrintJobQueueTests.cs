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
    Assert.Equal("first", _printJobQueue.ProcessNext());
    Assert.Equal("second", _printJobQueue.ProcessNext());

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

  [Fact]
  public void PrintJobQueue_PendingCount_CountsWell()
  {
    Assert.Equal(0, _printJobQueue.PendingCount);

    _printJobQueue.AddJob("Report.pdf");
    Assert.Equal(1, _printJobQueue.PendingCount);

    _printJobQueue.ProcessNext();
    Assert.Equal(0, _printJobQueue.PendingCount);
  }
}