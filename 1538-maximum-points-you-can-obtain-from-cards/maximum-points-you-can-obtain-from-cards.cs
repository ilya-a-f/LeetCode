public class Solution
{
    public int MaxScore(int[] cardPoints, int k)
    {
        var minScore = int.MaxValue;
        var (sumScore, curScore) = (0, 0);
        var n = cardPoints.Length - k;

        for (var i = 0; i < cardPoints.Length; i++)
        {
            sumScore += cardPoints[i];
            curScore += cardPoints[i];

            if (i >= n)
                curScore -= cardPoints[i - n];

            if (i >= n - 1)
                minScore = Math.Min(minScore, curScore);
        }

        return sumScore - minScore;      
    }
}