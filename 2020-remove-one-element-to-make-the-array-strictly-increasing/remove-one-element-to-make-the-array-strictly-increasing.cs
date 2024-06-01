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

        //Console.WriteLine(prefix + " " + suffix);

        // already strictly increasing
        if (suffix == 0)
            return true;

        // need to remove more than one element
        if (prefix + 1 != suffix)
            return false;

        if (prefix == 0 || nums[prefix - 1] < nums[suffix])
        {
//Console.WriteLine("1");
            return true;
        }

        
        if (suffix + 1 == nums.Length || nums[prefix] < nums[suffix + 1])
        {
            //Console.WriteLine("2");
            return true;
        }

        return false;
    }
}