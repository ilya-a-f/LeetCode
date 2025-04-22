public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var i = 0;

        foreach (ref var num in nums.AsSpan())
        {
            if ((num %= 2) == 0)
            {
                (num, nums[i]) = (nums[i], num);
                i += 1;
            }
        }

        return nums;
    }
}