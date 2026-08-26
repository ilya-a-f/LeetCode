public class Solution
{
    public int NumTeams(int[] rating)
    {
        var result = 0;
        var n = rating.Length;
        var leftLT  = new int[n];
        var leftGT  = new int[n];
        var rightLT = new int[n];
        var rightGT = new int[n];

        for (var r = 0; r < n; r++)
        for (var l = 0; l < r; l++)
        {
            leftLT[r]  += rating[l] < rating[r] ? 1 : 0;
            leftGT[r]  += rating[l] > rating[r] ? 1 : 0;
            rightGT[l] += rating[l] < rating[r] ? 1 : 0;
            rightLT[l] += rating[l] > rating[r] ? 1 : 0;
        }

        for (var i = 0; i < n; i++)
        {
            result += leftLT[i] * rightGT[i];
            result += leftGT[i] * rightLT[i];
        }

        return result;
    }
}