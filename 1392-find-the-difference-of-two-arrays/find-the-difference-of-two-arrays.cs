public class Solution
{
    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2)
    {
        return [Difference(nums1, nums2), Difference(nums2, nums1)];
    }

    public IList<int> Difference(int[] nums1, int[] nums2)
    {
        var set = nums2.ToHashSet();
        var result = new List<int>();

        foreach (var num in nums1)
        {
            if (set.Add(num))
                result.Add(num);
        }

        return result;
    }
}