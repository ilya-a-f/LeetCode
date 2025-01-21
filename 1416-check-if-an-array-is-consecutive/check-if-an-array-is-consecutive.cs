public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var delta = nums.Min() - 1;

        foreach (ref var num in nums.AsSpan())
            num -= delta;

        foreach (var num in nums)
        {
            var idx = Math.Abs(num) - 1;

            if (idx >= nums.Length)
                return false;
            
            if ((nums[idx] *= -1) > 0)
                return false;
        }

        return true;
    }
}