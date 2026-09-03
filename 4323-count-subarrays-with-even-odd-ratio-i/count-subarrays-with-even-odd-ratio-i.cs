public class Solution
{
    public int CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0;
        var n = nums.Length;
        var prefix = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i] % 2;
        }

        for (var i = 0; i < n; i++)
        for (var j = i; j < n; j++)
        {
            var y = prefix[j + 1] - prefix[i];
            var x = j - i + 1 - y;

            if (y > 0 && x * b <= y * a)
                result += 1;
        }

        return result;
    }
}