public class Solution
{
    public int[] AnagramMappings(int[] nums1, int[] nums2)
    {
        var dict = Enumerable
            .Range(0, nums2.Length)
            .GroupBy(i => nums2[i], i => i)
            .ToDictionary(gr => gr.Key, gr => new Queue<int>(gr));

        return Array.ConvertAll(nums1, num => dict[num].Dequeue());
    }
}