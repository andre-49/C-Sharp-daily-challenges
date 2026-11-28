using System;

public static class WordCounter
{
    public static int CountOccurrences(string? text, string? targetWord)
    {
        bool isTextEmpty = string.IsNullOrWhiteSpace(text);
        bool isTargetWordEmpty = string.IsNullOrWhiteSpace(targetWord);
        if (isTargetWordEmpty || isTextEmpty) return 0;
        text = text.ToLower();
        targetWord = targetWord.ToLower();
        TrimPunctuation(ref targetWord);
        int wordCounter = 0;
        string[] textArray = text.Split(" ");
        Array.ForEach(textArray, word =>
        {
            var w = word;
            TrimPunctuation(ref w);
            if (w == targetWord.Trim()) wordCounter++;
        });
        return wordCounter;
    }
    public static void TrimPunctuation(ref string word)
    {
        char[] punctuations = [',', '.', '!', '?', ';', ':', '(', ')', '[', ']'];
        if (punctuations.Contains(word[0]))
        {
            word = word[1..];
            TrimPunctuation(ref word);
        }
        if (punctuations.Contains(word[^1]))
        {
            word = word[..^1];
            TrimPunctuation(ref word);
        }
    }
}