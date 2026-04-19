public class Solution
{
    public int FirstStableIndex(int[] nums, int k)
    {
        var n = nums.Length;
        var mins = new int[n];
        var maxs = new int[n];
        var min = int.MaxValue;
        var max = int.MinValue;

        for (int i = 0, j = n - 1; i < n; i++, j--)
        {
            max = maxs[i] = Math.Max(max, nums[i]);
            min = mins[j] = Math.Min(min, nums[j]);
        }

        for (var i = 0; i < n; i++)
        {
            if (maxs[i] - mins[i] <= k)
                return i;
        }

        return -1;
    }
}