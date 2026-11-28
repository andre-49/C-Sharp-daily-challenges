# **Word Occurrence Counter**

15 minutes

## **Trainee instructions**

**Scenario**

You are building a small text-processing utility. It needs to count how many times a particular word appears in a sentence or paragraph.

Your task is to complete `WordCounter.CountOccurrences` so that the supplied tests pass.

**Requirements**

1. Split the input text into words using whitespace as the separator.
2. Count only complete word matches, not partial matches.
3. Matching must be case-insensitive.
4. Ignore the punctuation characters `. , ! ? ; : ( ) [ ]` when they appear at the beginning or end of a word.
5. Return `0` if the text is null, empty, or whitespace, or if the target word is null, empty, or whitespace.

For this exercise, punctuation inside a word is not removed. For example, `co-op` and `coop` are different words.

### **Starter code**
Create `WordCounter.cs`:

```csharp
using System;

public static class WordCounter
{
    public static int CountOccurrences(string? text, string? targetWord)
    {
        // TODO: Implement the requirements.

        return 0;
    }
}
```

The starter implementation compiles but intentionally does not satisfy the positive test cases.

### **Provided tests**

Create `WordCounterTests.cs` in your xUnit test project:

```csharp
using Xunit;

public class WordCounterTests
{
    [Fact]
    public void CountOccurrences_ShouldIgnoreCase()
    {
        var result = WordCounter.CountOccurrences(
            "Cat cat CAT",
            "cat"
        );

        Assert.Equal(3, result);
    }

    [Fact]
    public void CountOccurrences_ShouldIgnorePunctuationAtWordBoundaries()
    {
        var result = WordCounter.CountOccurrences(
            "cat, dog! (cat).",
            "cat!"
        );

        Assert.Equal(2, result);
    }

    [Fact]
    public void CountOccurrences_ShouldMatchCompleteWordsOnly()
    {
        var result = WordCounter.CountOccurrences(
            "concatenate cat scatter",
            "cat"
        );

        Assert.Equal(1, result);
    }

    [Fact]
    public void CountOccurrences_ShouldPreserveInternalPunctuation()
    {
        var result = WordCounter.CountOccurrences(
            "co-op coop",
            "coop"
        );

        Assert.Equal(1, result);
    }

    [Theory]
    [InlineData(null, "cat", 0)]
    [InlineData("   ", "cat", 0)]
    [InlineData("cat", null, 0)]
    [InlineData("cat", "  ", 0)]
    public void CountOccurrences_InvalidInput_ShouldReturnZero(
        string? text,
        string? targetWord,
        int expected)
    {
        var result = WordCounter.CountOccurrences(text, targetWord);

        Assert.Equal(expected, result);
    }
}
```

**Your objective:** Implement the method without modifying the tests.