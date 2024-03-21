public class Solution
{
    public int MostWordsFound(string[] sentences) =>
        sentences.Max(s => s.Count(c => c == ' ') + 1);
}