public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();
        var mark = 1_000_000;

        foreach (var num in nums)
        {
            var idx = num >= mark ? num - mark : num;
            idx -= min;

            if (idx < 0 || idx >= nums.Length || nums[idx] >= mark)
                return false;
            
            nums[idx] += 1_000_000;
        }

        foreach (ref var num in nums.AsSpan())
            num -= 1_000_000;

        return true;
    }
}