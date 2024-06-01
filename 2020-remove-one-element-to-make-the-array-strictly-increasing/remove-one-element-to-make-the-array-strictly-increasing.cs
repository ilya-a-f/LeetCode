public class Solution
{
    public bool CanBeIncreasing(int[] nums)
    {
        var prefix = 0;
        while (prefix + 1 < nums.Length && nums[prefix + 1] > nums[prefix])
            prefix += 1;

        var suffix = nums.Length - 1;
        while (suffix - 1 >= 0 && nums[suffix - 1] < nums[suffix])
            suffix -= 1;

        if (suffix == 0 || prefix == nums.Length - 1)
            return true;

        if (prefix + 1 != suffix)
            return false;

        if (prefix == 0 || suffix == nums.Length - 1)
            return true;

        if (nums[prefix - 1] < nums[suffix] || nums[prefix] < nums[suffix + 1])
            return true;

        return false;
    }
}