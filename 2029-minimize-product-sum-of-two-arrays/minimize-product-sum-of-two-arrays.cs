public class Solution
{
    public int MinProductSum(int[] nums1, int[] nums2) =>
        nums1.Order().Zip(nums2.OrderDescending()).Sum(p => p.First * p.Second);
}