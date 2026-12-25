public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        var result = int.MinValue;
        var n = nums.Length;

        var suffixSum = 0;
        var suffix = new int[n];
        var suffixMax = int.MinValue;

        var prefixSum = 0;
        var prefix = new int[n];
        var prefixMax = int.MinValue;

        var currentSum = 0;
        var currentMax = int.MinValue;

        for (var i = 0; i < n; i++)
        {
            prefixSum += nums[i];
            prefixMax = Math.Max(prefixMax, prefixSum);
            prefix[i] = prefixMax;

            var j = n - i - 1;
            suffixSum += nums[j];
            suffixMax = Math.Max(suffixMax, suffixSum);
            suffix[j] = suffixMax;
        }

        // Console.WriteLine(string.Join(", ", prefix));
        // Console.WriteLine(string.Join(", ", suffix));

        for (var i = 0; i < n; i++)
        {
            currentSum = Math.Max(currentSum + nums[i], nums[i]);
            currentMax = Math.Max(currentMax, currentSum);
            var cycleSum = prefix[i] + suffix.ElementAtOrDefault(i + 1);
            //Console.WriteLine($"i={i} sum={currentSum} max={currentMax}");
            result = Math.Max(result, currentMax);
            result = Math.Max(result, cycleSum);
        }

        return result;
    }
}