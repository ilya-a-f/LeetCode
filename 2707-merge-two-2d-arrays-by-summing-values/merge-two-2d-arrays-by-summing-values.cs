public class Solution
{
    public int[][] MergeArrays(int[][] nums1, int[][] nums2) =>
        new SortedDictionary<int, int>()
            .MergeArray(nums1)
            .MergeArray(nums2)
            .Select(kv => new int[] { kv.Key, kv.Value })
            .ToArray();
}

public static class Extenstions
{
    public static IDictionary<int, int> MergeArray(
        this IDictionary<int, int> dict, int[][] nums)
    {
        foreach (var num in nums)
        {
            dict.TryGetValue(num[0], out var val);
            dict[num[0]] = num[1] + val;
        }

        return dict;
    }
}