public class Solution
{
    public int MaximumNumberOfStringPairs(string[] words) => words
        .GroupBy(word => string.Concat(word.Order()))
        .Count(gr => gr.Count() == 2);
}