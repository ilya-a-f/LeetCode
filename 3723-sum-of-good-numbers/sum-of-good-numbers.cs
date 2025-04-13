public class Solution
{
    public int SumOfGoodNumbers(int[] nums, int k)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] > GetAt(i - k) &&
                nums[i] > GetAt(i + k))
                result += nums[i];
        }

        return result;

        int GetAt(int i) => i >= 0 && i < nums.Length ? nums[i] : int.MinValue;
    }
}