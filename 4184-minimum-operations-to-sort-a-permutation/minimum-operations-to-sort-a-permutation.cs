public class Solution
{
    public int MinOperations(int[] nums)
    {
        var n = nums.Length;
        if (n == 1) return 0;

        var count = 0;
        var prev = nums[^1];
        var index = nums.IndexOf(0);

        foreach (var curr in nums)
            if (prev > (prev = curr))
                count += 1;

        if (count == 1)
            return Math.Min(index, 2 + n - index);

        if (count == n - 1)
            return Math.Min(index + 2, n - index);

        return -1;
    }
}