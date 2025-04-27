public class Solution
{
    public int FindMaxLength(int[] nums)
    {
        var balance = 0;
        var result = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            balance += 2 * nums[i] - 1;
            var start = dict.GetValueOrDefault(balance, int.MaxValue);
            result = Math.Max(result, i - start);
            dict.TryAdd(balance, i);
        }

        return result;
    }
}