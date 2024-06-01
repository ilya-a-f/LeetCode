public class Solution
{
    public bool CheckPossibility(int[] nums)
    {
        // end of increasing prefix
        var prefix = 0;
        while (prefix + 1 < nums.Length && nums[prefix + 1] >= nums[prefix])
            prefix += 1;

        // start of increasing suffix
        var suffix = nums.Length - 1;
        while (suffix - 1 >= 0 && nums[suffix - 1] <= nums[suffix])
            suffix -= 1;

        // whole array already increasing
        if (suffix == 0)
            return true;

        // need to remove more than one element
        if (suffix - prefix > 1)
            return false;

        // try to delete last element of prefix
        if (prefix == 0 || nums[prefix - 1] <= nums[suffix])
            return true;

        // try to delete first element of suffix
        if (suffix == nums.Length - 1 || nums[prefix] <= nums[suffix + 1])
            return true;

        return false;
    }
}