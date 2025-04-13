public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < nums.Length; i++)
        {
            if ((i - k <  0 || nums[i] > nums[i - k]) &&
                (i + k >= n || nums[i] > nums[i + k]))
                result += nums[i];
        }

        return result;
    }
}