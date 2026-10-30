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
            dict1.TryAdd(nums1[i], i);
            dict2.TryAdd(nums2[i], i);
        }

        foreach (var (num, i) in dict1)
        {
            if (dict2.TryGetValue(num, out var j))
                result = Math.Min(result, i + j);
        }

        return result == int.MaxValue ? -1 : result;
    }
}