public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        var sum = 0;
        var result = int.MaxValue;

        for (int i = 0, j = 0; i < nums.Length;)
        {
            sum += nums[i++];

            while (sum >= target)
            {
                result = Math.Min(result, i - j);
                sum -= nums[j++];
            }
        }

        return result == int.MaxValue ? 0 : result;
    }
}