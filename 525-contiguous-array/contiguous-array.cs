public class Solution
{
    public int FindMaxLength(int[] nums)
    {
        var result = 0;
        var balance = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            balance += nums[i];
            balance -= 1 - nums[i];

            if (!dict.TryAdd(balance, i))
                result = Math.Max(result, i - dict[balance]);
        }

        return result;
    }
}