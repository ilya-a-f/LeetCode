public class Solution
{
    public int[] LimitOccurrences(int[] nums, int k)
    {
        var length = 0;
        var counter = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var prev = (length == 0) ? int.MinValue : nums[length - 1];
            counter = (nums[i] == prev) ? counter + 1 : 1;

            if (counter <= k)
                nums[length++] = nums[i];
        }

        return nums[..length];
    }
}