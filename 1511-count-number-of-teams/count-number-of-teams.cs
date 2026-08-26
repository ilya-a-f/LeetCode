public class Solution
{
    public int NumTeams(int[] rating)
    {
        var result = 0;
        var n = rating.Length;

        for (var i = 0    ; i < n; i++)
        for (var j = i + 1; j < n; j++)
        for (var k = j + 1; k < n; k++)
        {
            if (rating[i] < rating[j] && rating[j] < rating[k])
                result += 1;

            if (rating[i] > rating[j] && rating[j] > rating[k])
                result += 1;
        }

        return result;
    }
}