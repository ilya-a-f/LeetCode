public class Solution
{
    public int GetMaximumGenerated(int n)
    {
        var nums = new int[n + 1];

        if (n > 0)
        {
            nums[1] = 1;
            for (var i = 2; i <= n; i++)
                nums[i] = nums[i / 2] + i % 2 * nums[i / 2 + 1];
        }

        return nums.Max();
    }
}