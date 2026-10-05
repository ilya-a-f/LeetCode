public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        var score = 0;
        var depth = 0;
        var closed = false;

        foreach (var c in s)
        {
            switch (c)
            {
                case '(':
                    depth += 1;
                    closed = false;
                    break;

                case ')' when closed:
                    depth -= 1;
                    break;

                case ')' when !closed:
                    depth -= 1;
                    closed = true;
                    score += 1 << depth;
                    break;
            }
        }

        return score;
    }
}