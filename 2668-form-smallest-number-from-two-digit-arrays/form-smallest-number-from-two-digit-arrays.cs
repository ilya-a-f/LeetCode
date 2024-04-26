public class Solution
{
    public int MinNumber(int[] nums1, int[] nums2) => new[]
    {
        nums1.Intersect(nums2).DefaultIfEmpty(int.MaxValue).Min(),
        nums1.Min() * 10 + nums2.Min(),
        nums2.Min() * 10 + nums1.Min(),
    }.Min();
}