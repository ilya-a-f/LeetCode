public class Solution
{
    public int[] Intersection(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1);
        Array.Sort(nums2);

        var prev = int.MinValue;
        var result = new List<int>();

        foreach (var num in nums1)
            if (prev != (prev = num) && Array.BinarySearch(nums2, num) >= 0)
                result.Add(num);

        return result.ToArray();
    }
}