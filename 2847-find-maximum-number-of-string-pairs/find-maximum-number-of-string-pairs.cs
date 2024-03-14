public class Solution
{
    public int MaximumNumberOfStringPairs(string[] words) => words
        .Where(word => word != string.Concat(word.Reverse()))
        .Select(word => string.Concat(word.Reverse()))
        .Intersect(words)
        .Count() / 2;
}