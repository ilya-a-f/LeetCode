public class Solution
{
    static int Score(char c) => c - 'a' + 1;

    public bool ScoreBalance(string s)
    {
        var score = s.Sum(Score);
        var left = 0;
        var right = score;

        foreach (var c in s)
        {
            left += Score(c);

            if (left == score - left)
                return true;
        }

        return false;
    }
}