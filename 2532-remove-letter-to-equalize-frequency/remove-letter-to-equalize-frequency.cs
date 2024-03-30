public class Solution
{
    public bool EqualFrequency(string word) =>
        Enumerable.Range(0, word.Length).Any(i => CountFreq(word, i) == 1);

        int CountFreq(string word, int exclude) =>
            Enumerable.Range(0, word.Length)
                .Where(i => i != exclude)
                .GroupBy(i => word[i])
                .Select(g => g.Count())
                .Distinct()
                .Count();
}