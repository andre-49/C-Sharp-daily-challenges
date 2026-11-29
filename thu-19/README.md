# **Print Job Queue**

15 minutes

Build from requirements

Today's challenge focuses on **collections, FIFO behavior, nullable reference types, and exception handling**.

**Scenario**

A company has a printer shared by several employees. When employees submit documents, the printer must process them in the order they were received.

Your task is to implement a `PrintJobQueue` class.

### **Starter code**

Create `PrintJobQueue.cs`:
```csharp
#nullable enable

using System;
using System.Collections.Generic;

public class PrintJobQueue
{
    private readonly Queue<string> _jobs = new();

    public void AddJob(string? jobName)
    {
        // TODO: Add a job to the queue.
    }

    public string? ProcessNext()
    {
        // TODO: Process and return the next job.
        return null;
    }

    public int PendingCount => _jobs.Count;
}
```

### **Requirements**

1. `AddJob` must add a job to the queue. Job names must not be null, empty, or whitespace; otherwise, throw `ArgumentException`.
2. Remove leading and trailing whitespace from valid job names before storing them.
3. `ProcessNext` must return and remove the oldest job (FIFO).
4. If there are no jobs, `ProcessNext` must return `null`.
5. `PendingCount` must always represent the number of jobs waiting to be processed.

### **Acceptance checks**
| Action | Expected result |
| --- | --- |
| Add `"Report.pdf"` | Pending count = 1 |
| Add `"Report.pdf"`, then `"Invoice.pdf"` | Processing returns `"Report.pdf"` first |
| Add `"  Report.pdf  "` | Processing returns `"Report.pdf"` |
| Process an empty queue | Returns `null` |
| Add `null`, `""`, or `"   "` | Throws `ArgumentException` |

### **Testing requirement**

Use **xUnit**  to write at least three tests covering:

- Processing jobs in FIFO order.
- Processing an empty queue.
- Rejecting an invalid job name.
