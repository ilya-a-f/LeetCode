public class Solution
{
    public int MinimumSum(int[] nums1, int[] nums2)
    {
        var n = nums1.Length;
        var result = int.MaxValue;
        var dict1 = new Dictionary<int, int>();
        var dict2 = new Dictionary<int, int>();

        for (var i = 0; i < n; i++)
        {
            if (dict2.TryAdd(nums2[i], i) &&
                dict1.TryGetValue(nums2[i], out var j1))
                result = Math.Min(result, i + j1);

            if (dict1.TryAdd(nums1[i], i) &&
                dict2.TryGetValue(nums1[i], out var j2))
                result = Math.Min(result, i + j2);

            if (result <= i)
                break;
        }

        return result == int.MaxValue ? -1 : result;
    }
}