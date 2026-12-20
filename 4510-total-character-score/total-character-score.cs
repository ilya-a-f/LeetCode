public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var score = 0;
        var dict = chars.Zip(limits).ToDictionary();
        var freq = word.CountBy(c => c).ToDictionary();
        return dict.Sum(kv => Math.Min(kv.Value, freq.GetValueOrDefault(kv.Key)));
    }
}