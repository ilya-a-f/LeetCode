public class Solution
{
    public int[] AnagramMappings(int[] nums1, int[] nums2)
    {
        var mapping = new int[nums1.Length];
        var dict = new Dictionary<int, Queue<int>>();

        for (var i = 0; i < nums2.Length; i++)
        {
            dict[nums2[i]] = dict.GetValueOrDefault(nums2[i]) ?? new();
            dict[nums2[i]].Enqueue(i);
        }

        for (var i = 0; i < nums1.Length; i++)
            mapping[i] = dict[nums1[i]].Dequeue();

        return mapping;
    }
}