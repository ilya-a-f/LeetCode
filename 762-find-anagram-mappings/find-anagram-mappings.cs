public class Solution
{
    public int[] AnagramMappings(int[] nums1, int[] nums2)
    {
        var dict = new Dictionary<int, List<int>>();

        for (var i = 0; i < nums2.Length; i++)
        {
            var num = nums2[i];

            if (!dict.TryGetValue(num, out var indexes))
                dict[num] = indexes = new();
            
            indexes.Add(i);
        }

        var mapping = new int[nums1.Length];

        for (var i = 0; i < nums1.Length; i++)
        {
            var num = nums1[i];
            var indexes = dict[num];
            mapping[i] = indexes[0];
            indexes.RemoveAt(0);
        }

        return mapping;
    }
}