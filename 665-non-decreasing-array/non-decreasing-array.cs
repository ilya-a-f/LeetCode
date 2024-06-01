public class Solution
{
    public bool CheckPossibility(int[] nums)
    {
        // find end of non-decreasing prefix
        var prefix = 0;
        while (prefix + 1 < nums.Length && nums[prefix + 1] >= nums[prefix])
            prefix += 1;

        // find start of non-decreasing suffix
        var suffix = nums.Length - 1;
        while (suffix - 1 >= 0 && nums[suffix - 1] <= nums[suffix])
            suffix -= 1;

        // if whole array already non-decreasing
        if (suffix == 0)
            return true;

        // if need to modify more than one element
        if (suffix - prefix > 1)
            return false;

        // if possible to modify last element of prefix
        if (prefix == 0 || nums[prefix - 1] <= nums[suffix])
            return true;

        // if possible to modify first element of suffix
        if (suffix == nums.Length - 1 || nums[prefix] <= nums[suffix + 1])
            return true;

        return false;
    }
}