public class Solution
{
    public int MinOperations(int[] nums)
    {
        var n = nums.Length;
        if (n == 1) return 0;

        var desc = 0;
        var zero = -1;
        var prev = nums[^1];

        for (var i = 0; i < n; i++)
        {
            if (nums[i] == 0)
                zero = i;

            if (prev > (prev = nums[i]))
                desc += 1;
        }

        if (desc == 1)
            return Math.Min(zero, 2 + n - zero);

        if (desc == n - 1)
            return Math.Min(zero + 2, n - zero);

        return -1;
    }
}