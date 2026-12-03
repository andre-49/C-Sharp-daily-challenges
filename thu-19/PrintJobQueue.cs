#nullable enable

using System;
using System.Collections.Generic;

public class PrintJobQueue
{
  private readonly Queue<string> _jobs = new();

  public void AddJob(string? jobName)
  {
    if (string.IsNullOrWhiteSpace(jobName))
      throw new ArgumentException("Please provide a job name");
    _jobs.Enqueue(jobName);
  }

  public string? ProcessNext()
  {
    return _jobs.Count == 0 ? null : _jobs.Dequeue();
  }

  public int PendingCount => _jobs.Count;
}