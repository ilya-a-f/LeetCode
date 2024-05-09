public class Solution
{
    public long MaximumHappinessSum(int[] happiness, int k)
    {
        Array.Sort(happiness);
        Array.Reverse(happiness);

        var result = 0L;
        for (var i = 0; i < k; i++)
        {
            result += Math.Max(happiness[i] - i, 0);
        }

        return result;
    }
}