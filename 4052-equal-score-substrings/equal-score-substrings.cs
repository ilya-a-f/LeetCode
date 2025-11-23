public class Solution
{
    public bool ScoreBalance(string s)
    {
        var score = s.Sum(c => c - 'a' + 1);

        for (var i = 0; i < s.Length; i++)
        {
            score -= 2 * (s[i] - 'a' + 1);
            if (score == 0)
                return true;
        }

        return false;
    }
}