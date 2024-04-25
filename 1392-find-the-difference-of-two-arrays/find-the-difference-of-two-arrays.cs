public class Solution
{
    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2) =>
        [[..Difference(nums1, nums2)], [..Difference(nums2, nums1)]];

    // same as nums1.Except(nums2);
    public IEnumerable<int> Difference(IEnumerable<int> nums1, IEnumerable<int> nums2)
    {
        var set = nums2.ToHashSet();

        foreach (var num in nums1)
            if (set.Add(num))
                yield return num;
    }
}