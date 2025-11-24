public class Solution
{
    public int MinimumDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dict1 = new Dictionary<int, int>();
        var dict2 = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (dict1.TryGetValue(nums[i], out var i1))
            {
                result = Math.Min(result, 2 * (i - i1));
            }
            if (dict2.TryGetValue(nums[i], out var i2))
            {
                dict1[nums[i]] = i2;
            }

            dict2[nums[i]] = i;
        }

        return result == int.MaxValue ? -1 : result;
    }
}