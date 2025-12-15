public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        Span<int> freq = stackalloc int[101];
        foreach (var num in nums)
            freq[num] += 1;

        int minCount = k, minSum = 0;
        int maxCount = k, maxSum = 0;

        for (var i = 0; minCount > 0 || maxCount > 0; i++)
        {
            var counti = Math.Min(minCount, freq[i]);;
            minSum += counti * i;
            minCount -= counti;

            var j = freq.Length - i - 1;
            var countj = Math.Min(maxCount, freq[j]);
            maxSum += countj * j;
            maxCount -= countj;
        }

        return maxSum - minSum;
    }
}