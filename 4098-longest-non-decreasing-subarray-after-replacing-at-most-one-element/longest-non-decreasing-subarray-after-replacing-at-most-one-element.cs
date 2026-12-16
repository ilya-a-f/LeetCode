public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefix = new int[n];
        var suffix = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (i > 0 && nums[i] >= nums[i - 1])
                prefix[i] = prefix[i - 1] + 1;
            else
                prefix[i] = 1;
        }

        for (var i = n - 1; i >= 0; i--)
        {
            if (i + 1 < n && nums[i] <= nums[i + 1])
                suffix[i] = suffix[i + 1] + 1;
            else
                suffix[i] = 1;
        }

        for (var i = 0; i < n; i++)
        {
            result = Math.Max(result, prefix[i]);

            if (i - 1 >= 0)
                result = Math.Max(result, prefix[i - 1] + 1);

            if (i + 1 < n)
                result = Math.Max(result, suffix[i + 1] + 1);

            var prev = i - 1 >= 0 ? nums[i - 1] : int.MinValue;
            var next = i + 1 <  n ? nums[i + 1] : int.MaxValue;

            if (prev <= next)
            {
                var lengthP = i - 1 >= 0 ? prefix[i - 1] : 0;
                var lengthS = i + 1 <  n ? suffix[i + 1] : 0;

                result = Math.Max(result, lengthP + lengthS + 1);
            }
        }

        return result;
    }
}