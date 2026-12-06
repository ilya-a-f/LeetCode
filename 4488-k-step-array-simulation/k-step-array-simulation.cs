public class Solution
{
    public int[] SimulateArray(int[] nums, int k)
    {
        var n = nums.Length;
        Span<int> updated = stackalloc int[n];

        nums.CopyTo(updated);

        while (k --> 0)
        {
            for (var i = 0; i < n; i++)
            {
                if (i > 0 && nums[i] > nums[i - 1])
                    updated[i] += 1;

                if (i < n - 1 && nums[i] <= nums[i + 1])
                    updated[i] -= 1;
            }

            updated.CopyTo(nums);
        }

        return nums;
    }
}