public class Solution
{
    public int MinProductSum(int[] nums1, int[] nums2) =>
        nums1.OrderDescending().Zip(nums2.Order()).Sum(p => p.First * p.Second);
}