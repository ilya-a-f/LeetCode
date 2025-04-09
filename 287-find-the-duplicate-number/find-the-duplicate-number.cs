public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            if (nums[i] == nums[j])
                return nums[i];
            else
                (nums[i], nums[j]) = (nums[j], nums[i]);
        }

        throw new Exception("Invalid input");
    }
}