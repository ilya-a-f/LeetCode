public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
            if (nums[i] != nums[0] + i)
                return false;

        return true;
    }
}