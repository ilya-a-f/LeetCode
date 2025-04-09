public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        while (true)
        {
            var i = nums[0];

            if (nums[0] != nums[i])
                (nums[0], nums[i]) = (nums[i], nums[0]);
            else
                return nums[0];
        }
    }
}