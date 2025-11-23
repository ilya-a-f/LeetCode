public class Solution
{
    static int Score(char c) => c - 'a' + 1;

    public bool ScoreBalance(string s)
    {
        var score = s.Sum(Score);

        foreach (var c in s)
        {
            score -= 2 * Score(c);

            if (score == 0)
                return true;

            if (score < 0)
                return false;
        }

        return false;
    }
}