public class Solution
{
    public int MaxScore(int[] cardPoints, int k)
    {
        var minScore = int.MaxValue;
        var m = cardPoints.Length - k;
        var (sumScore, curScore) = (0, 0);

        for (var i = 0; i < cardPoints.Length; i++)
        {
            sumScore += cardPoints[i];
            curScore += cardPoints[i];

            if (i >= m)
                curScore -= cardPoints[i - m];

            if (i >= m - 1)
                minScore = Math.Min(minScore, curScore);
        }

        return sumScore - minScore;
    }
}