public class Solution
{
    public int[] LimitOccurrences(int[] nums, int k)
    {
        var length = 1;
        var counter = 1;
        var prev = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] != prev)
                counter = 0;

            if (++counter <= k)
                nums[length++] = nums[i];

            prev = nums[i];
        }

        return nums[..length];
    }
}