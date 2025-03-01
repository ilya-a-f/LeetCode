public class Solution
{
    public int[] ApplyOperations(int[] nums)
    {
        var n = nums.Length;
        var j = 0;
        
        for (var i = 0; i < n; i++)
        {
            if (i + 1 < n && nums[i] == nums[i + 1])
            {
                nums[i] <<= 1;
                nums[i + 1] = 0;
            }

            if (nums[i] != 0)
                nums[j++] = nums[i];
        }

        while (j < n)
            nums[j++] = 0;

        return nums;
    }
}