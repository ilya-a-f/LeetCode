public class Solution
{
    public int BagOfTokensScore(int[] tokens, int power)
    {
        Array.Sort(tokens);

        var left = 0;
        var right = tokens.Length - 1;
        var (score, maxScore) = (0, 0);

        while (left <= right)
        {
            if (power >= tokens[left])
            {
                power -= tokens[left++];
                maxScore = Math.Max(++score, maxScore);
            }
            else if (score > 0)
            {
                power += tokens[right--];
                score--;
            }
            else
                break;
        }

        return maxScore;
    }
}