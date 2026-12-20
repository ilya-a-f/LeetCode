public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var freq = word.CountBy(c => c).ToDictionary();
        return chars.Zip(limits).Sum(p => Math.Min(
            freq.GetValueOrDefault(p.First),
            p.Second));
    }
}