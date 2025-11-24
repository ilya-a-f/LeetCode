public class Solution
{
    public int MinimumDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dict_j = new Dictionary<int, int>();
        var dict_k = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (dict_j.TryGetValue(nums[i], out var j))
                result = Math.Min(result, 2 * (i - j));

            if (dict_k.TryGetValue(nums[i], out var k))
                dict_j[nums[i]] = k;

            dict_k[nums[i]] = i;
        }

        return result == int.MaxValue ? -1 : result;
    }
}