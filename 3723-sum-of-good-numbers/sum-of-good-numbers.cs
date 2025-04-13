public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] > NumberAtOrMinValue(i - k) &&
                nums[i] > NumberAtOrMinValue(i + k))
                result += nums[i];
        }

        return result;

        int NumberAtOrMinValue(int i) =>
            i >= 0 && i < nums.Length ? nums[i] : int.MinValue;
    }
}