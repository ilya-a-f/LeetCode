public class Solution
{
    public int Hash(string w) => 1 << w[0] | 1 << w[1];

    public int MaximumNumberOfStringPairs(string[] words) =>
        words.Length - words.DistinctBy(Hash).Count();
}