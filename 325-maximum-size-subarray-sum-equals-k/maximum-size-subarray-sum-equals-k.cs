public class Solution
{
    public int MaxSubArrayLen(int[] nums, int k)
    {
        var sum = 0;
        var result = 0;
        var dict = new Dictionary<int, int>();
        dict[0] = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];

            if (dict.TryGetValue(sum - k, out var j))
                result = Math.Max(result, i - j);

            dict.TryAdd(sum, i);
        }

        return result;
    }
}