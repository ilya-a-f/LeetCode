public class Solution
{
    public int CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0;
        var n = nums.Length;
        var prefix = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var isEven = nums[i] % 2 == 0 ? 1 : 0;
            prefix[i + 1] = prefix[i] + isEven;
        }

        for (var i = 0; i < n; i++)
        for (var j = i; j < n; j++)
        {
            var x = prefix[j + 1] - prefix[i];
            var y = j - i + 1 - x;

            if (y > 0 && x * b <= y * a)
                result += 1;
        }

        return result;
    }
}