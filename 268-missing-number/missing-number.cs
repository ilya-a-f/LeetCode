public class Solution
{
    public int MissingNumber(int[] nums)
    {
        nums = [..nums, 0];

        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i++;
        }

        for (var i = 0; i < nums.Length; i++)
            if (nums[i] != i)
                return i;
            
        return 0;
    }
}