public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        var score = 0;
        var level = 0;
        var closed = false;

        foreach (var c in s)
        {
            switch (c)
            {
                case '(':
                    closed = false;
                    level += 1;
                    break;

                case ')' when closed:
                    level -= 1;
                    break;

                case ')' when !closed:
                    closed = true;
                    level -= 1;
                    score += 1 << level;
                    break;
            }
        }

        return score;
    }
}