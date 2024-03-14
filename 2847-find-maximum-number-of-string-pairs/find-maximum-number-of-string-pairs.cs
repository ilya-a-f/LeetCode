public class Solution
{
    public int MaximumNumberOfStringPairs(string[] words) =>
        words.Length - words.DistinctBy(w => string.Concat(w.Order())).Count();
}