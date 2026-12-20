public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var score = 0;
        var dict = chars.Zip(limits).ToDictionary();
        var freq = word.CountBy(c => c).ToDictionary();

        foreach (var (c, count) in freq)
            score += Math.Min(count, dict.GetValueOrDefault(c));

        return score;
    }
}