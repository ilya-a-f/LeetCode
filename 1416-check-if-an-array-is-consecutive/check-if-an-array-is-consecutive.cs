public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();

        foreach (var num in nums)
        {
            var idx = num >= 1_000_000 ? num - 1_000_000 : num;
            idx -= min;

            if (idx < 0 || idx >= nums.Length || nums[idx] >= 1_000_000)
                return false;
            else
                nums[idx] += 1_000_000;
        }

        return nums.All(num => num >= 1_000_000);
    }
}