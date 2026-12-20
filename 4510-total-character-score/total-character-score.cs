public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var score = 0;
        var dict = chars.Zip(limits).ToDictionary();
        var freq = word.CountBy(c => c).ToDictionary();

        for (var c = 'a'; c <= 'z'; c++)
        {
            var f1 = dict.GetValueOrDefault(c);
            var f2 = freq.GetValueOrDefault(c);
            score += Math.Min(f1, f2);
        }

        return score;
    }
}