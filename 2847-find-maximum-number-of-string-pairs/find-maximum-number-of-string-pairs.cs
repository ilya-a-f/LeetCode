public class Solution
{
    public int MaximumNumberOfStringPairs(string[] words) =>
        words.Length - words.DistinctBy(w => 1 << w[0] | 1 << w[1]).Count();
}
