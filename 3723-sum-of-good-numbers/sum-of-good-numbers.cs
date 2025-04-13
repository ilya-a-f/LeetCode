public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] > GetOrDefault(i - k) &&
                nums[i] > GetOrDefault(i + k))
                result += nums[i];
        }

        return result;

        int GetOrDefault(int i, int @default = int.MinValue) =>
            i >= 0 && i < nums.Length ? nums[i] : @default;
    }
}