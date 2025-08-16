public class Solution
{
    public int MinRemoval(int[] nums, int k)
    {
        Array.Sort(nums);
        var minRemoval = int.MaxValue;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            while (1L * nums[beg] * k < nums[end])
                beg += 1;

            var length = end - beg + 1;
            var removal = nums.Length - length;
            minRemoval = Math.Min(removal, minRemoval);
        }

        return minRemoval;
    }
}