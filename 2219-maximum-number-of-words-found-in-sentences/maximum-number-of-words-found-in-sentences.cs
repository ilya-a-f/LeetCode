public class Solution
{
    public int MostWordsFound(string[] sentences) =>
        sentences.Max(s => s.Count(char.IsWhiteSpace)) + 1;
}