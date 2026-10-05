public class Solution
{
    public int ScoreOfParentheses(string s)
    {
        int score = 0, depth = 0;
        bool skipScoring = false;

        foreach (var c in s)
        {
            switch (c)
            {
                case '(':
                    depth += 1;
                    skipScoring = false;
                    break;

                case ')' when skipScoring:
                    depth -= 1;
                    break;

                case ')' when !skipScoring:
                    depth -= 1;
                    score += 1 << depth;
                    skipScoring = true;
                    break;
            }
        }

        return score;
    }
}