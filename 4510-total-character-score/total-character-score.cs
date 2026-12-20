public class Solution
{
    public int CalculateScore(string word, string chars, int[] limits)
    {
        var score = 0;
        var dict = chars.Zip(limits).ToDictionary();

        foreach (var c in word)
        {
            if (!dict.ContainsKey(c))
                continue;

            if (--dict[c] == 0)
                dict.Remove(c);

            score += 1;
        }

        return score;
    }
}