public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
            {
                if (i + 2 >= nums.Length)
                    return -1;
                
                result += 1;
                nums[i + 0] = 1 - nums[i + 0];
                nums[i + 1] = 1 - nums[i + 1];
                nums[i + 2] = 1 - nums[i + 2];
            }
        }

        return result;
    }
}