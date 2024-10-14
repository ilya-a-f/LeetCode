public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var masks = startWords.Select(Mask).ToHashSet();

        return targetWords.Count(word =>
        {
            var mask = Mask(word);
            return word.Any(c => masks.Contains(mask ^ 1 << c));
        });

        int Mask(string s) => s.Aggregate(0, (a, c) => a | 1 << c);
    }
}