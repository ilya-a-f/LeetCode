public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i += 1;
        }

        return nums[0];
    }
}