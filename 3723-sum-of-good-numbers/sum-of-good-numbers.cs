public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] > nums.ElementAtOrDefault(i - k) &&
                nums[i] > nums.ElementAtOrDefault(i + k))
                result += nums[i];
        }

        return result;
    }
}