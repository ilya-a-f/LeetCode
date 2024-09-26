public class Solution
{
    public int[] AnagramMappings(int[] nums1, int[] nums2)
    {
        var dict = new Dictionary<int, Queue<int>>();

        for (var i = 0; i < nums2.Length; i++)
        {
            if (!dict.TryGetValue(nums2[i], out var indexes))
                dict[nums2[i]] = indexes = new();

            indexes.Enqueue(i);
        }

        return nums1.Select(num => dict[num].Dequeue()).ToArray();
    }
}