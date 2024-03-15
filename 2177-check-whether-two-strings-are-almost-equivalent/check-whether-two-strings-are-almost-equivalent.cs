public class Solution
{
    public bool CheckAlmostEquivalent(string word1, string word2) =>
        Enumerable.Range('a', 'z' - 'a' + 1)
            .Select(n => (char)n)
            .Select(c => Math.Abs(
                word1.Count(w => w == c) -
                word2.Count(w => w == c)))
            .All(diff => diff <= 3);

}