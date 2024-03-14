public class Solution
{
    public int MaximumNumberOfStringPairs(string[] words) => words.Length - words
        .DistinctBy(word => string.Concat(word.Order()))
        .Count();
}