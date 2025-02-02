public class Solution
{
    public int MissingNumber(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            if (j < nums.Length && nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i++;
        }

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == nums.Length)
                return i;
        }
            
        return nums.Length;
    }
}