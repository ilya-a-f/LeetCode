public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var i = nums[0];

        while (i != nums[i])
            (i, nums[i]) = (nums[i], i);

        return i;
    }
}