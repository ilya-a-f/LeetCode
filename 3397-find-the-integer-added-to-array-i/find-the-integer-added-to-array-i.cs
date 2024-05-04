public class Solution
{
    public int AddedInteger(int[] nums1, int[] nums2) => nums2.Min() - nums1.Min();
}