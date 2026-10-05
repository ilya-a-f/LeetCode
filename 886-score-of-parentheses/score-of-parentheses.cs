public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        var score = 0;
        var level = 0;
        var added = false;

        foreach (var c in s)
        {
            switch (c)
            {
                case '(':
                    added = false;
                    level += 1;
                    break;

                case ')' when added:
                    level -= 1;
                    break;

                case ')' when !added:
                    added = true;
                    level -= 1;
                    score += 1 << level;
                    break;
            }
        }

        return score;
    }
}