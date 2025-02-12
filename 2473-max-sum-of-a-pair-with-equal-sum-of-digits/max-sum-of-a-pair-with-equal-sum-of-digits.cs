public class Solution
{
    public int MaximumSum(int[] nums)
    {
        var result = -1;
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var sum = num.ToString().Sum(c => c - '0');

            if (!dict.TryAdd(sum, num))
            {
                result = Math.Max(result, dict[sum] + num);
                dict[sum] = Math.Max(dict[sum], num);
            }
        }

        return result;
    }
}