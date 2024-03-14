public class Solution
{
    public int Hash(string w) => w[0] > w[1] ? w[0] * 26 + w[1] : w[1] * 26 + w[0];

    public int MaximumNumberOfStringPairs(string[] words) =>
        words.Length - words.DistinctBy(Hash).Count();
}