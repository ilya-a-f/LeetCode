public class Solution
{
    public int CountRatioSubarrays(int[] nums, int a, int b)
    {
        int n = 0, x = 0, y = 0;

        for (var i = 0; i < nums.Length; i++, x = y = 0)
        for (var j = i; j < nums.Length; j++)
        {
            x += nums[j] % 2 == 0 ? 1 : 0;
            y += nums[j] % 2 != 0 ? 1 : 0;
            n += (b * x <= a * y) ? 1 : 0;
        }

        return n;
    }
}