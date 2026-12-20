public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var freq = word.CountBy(c => c).ToDictionary();
        return limits.Zip(chars).Sum(p =>
            Math.Min(p.First, freq.GetValueOrDefault(p.Second)));
    }
}