public class Solution
{
    const int mark = 1_000_000;

    public bool IsConsecutive(int[] nums)
    {
        var min = int.MaxValue;
        foreach (var num in nums)
            min = Math.Min(min, num);

        foreach (var num in nums)
        {
            var idx = num >= mark ? num - mark : num;
            idx -= min;

            if (idx < 0 || idx >= nums.Length || nums[idx] >= mark)
                return false;
            
            nums[idx] += mark;
        }

        for (var i = 0; i < nums.Length; i++)
            nums[i] -= 1_000_000;

        return true;
    }
}