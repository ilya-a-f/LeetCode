public class Solution
{
    public int[] LimitOccurrences(int[] nums, int k)
    {
        var len = 1;
        var counter = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[len - 1] != nums[i])
                counter = 0;

            if (++counter <= k)
                nums[len++] = nums[i];
        }

        return nums[..len];
    }
}