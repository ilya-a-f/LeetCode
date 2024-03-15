public class Solution
{
    public bool CheckAlmostEquivalent(string word1, string word2) =>
        Enumerable.Range('a', 'z' - 'a' + 1)
            .All(c => 3 >= Math.Abs(
                word1.Count(w => w == (char)c) -
                word2.Count(w => w == (char)c)));
}