public class Solution
{
    public int NumberOfArithmeticSlices(int[] nums)
    {
        var result = 0;
        var length = 0;

        for (var i = 2; i < nums.Length; i++)
        {
            if (nums[i] - nums[i - 1] == nums[i - 1] - nums[i - 2])
            {
                length += 1;
            }
            else
            {
                length = 0;
            }

            result += length;
        }

        return result;
    }
}