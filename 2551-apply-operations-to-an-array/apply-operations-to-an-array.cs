public class Solution
{
    public int[] ApplyOperations(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];
        var j = 0;
        
        for (var i = 0; i < n; i++)
        {
            if (i + 1 < n && nums[i] == nums[i + 1])
            {
                nums[i] <<= 1;
                nums[i + 1] = 0;
            }

            if (nums[i] != 0)
                result[j++] = nums[i];
        }

        return result;
    }
}