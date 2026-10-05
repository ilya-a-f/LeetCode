public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        var score = 0;
        var level = 0;
        var added = false;

        foreach (var c in s)
        {
            if (c == '(')
            {
                added = false;
                level += 1;
            }

            if (c == ')')
            {
                score += added ? 0 : 1 << level - 1;
                level -= 1;
                added = true;
            }
        }

        return score;
    }
}