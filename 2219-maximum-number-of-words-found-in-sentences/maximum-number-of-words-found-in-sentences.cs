public class Solution
{
    public int MostWordsFound(string[] sentences) =>
        sentences.Max(s => s.Split().Count());
}