public class Solution
{
    public int MinimumDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dict1 = new Dictionary<int, int>();
        var dict2 = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (dict1.TryGetValue(nums[i], out var j))
                result = Math.Min(result, 2 * (i - j));

            if (dict2.TryGetValue(nums[i], out var k))
                dict1[nums[i]] = k;

            dict2[nums[i]] = i;
        }

        return result == int.MaxValue ? -1 : result;
    }
}