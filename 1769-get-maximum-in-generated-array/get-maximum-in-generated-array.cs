public class Solution
{
    public int GetMaximumGenerated(int n)
    {
        if (n == 0)
            return 0;

        var nums = new int[n + 1];
        var max = nums[1] = 1;

        for (var i = 2; i <= n; i++)
        {
            nums[i] = nums[i / 2];

            if (int.IsOddInteger(i))
                nums[i] += nums[i / 2 + 1];

            max = Math.Max(max, nums[i]);
        }

        return max;
    }
}