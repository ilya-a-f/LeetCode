public class Solution
{
    public int CountDominantElements(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            var sum = 0;
            var count = 0;

            count += i - 1 >= 0 ? 1 : 0;
            count += i + 1 <  n ? 1 : 0;

            sum += i - 1 >= 0 ? nums[i - 1] : 0;
            sum += i + 1 <  n ? nums[i + 1] : 0;

            result += nums[i] * count >= sum ? 1 : 0;
        }

        return result;
    }
}