public class Solution
{
    public int[] ApplyOperations(int[] nums)
    {
        var write = 0;
        
        for (var read = 0; read < nums.Length; read++)
        {
            if (read + 1 < nums.Length && nums[read] == nums[read + 1])
            {
                nums[read] <<= 1;
                nums[read + 1] = 0;
            }

            if (nums[read] != 0)
            {
                (nums[read], nums[write]) = (nums[write], nums[read]);
                write += 1;
            }
        }

        return nums;
    }
}