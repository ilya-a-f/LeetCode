public class Solution
{
    public int NumberOfPairs(int[] nums1, int[] nums2, int k) =>
        nums1.Sum(n1 => nums2.Count(n2 => n1 % (n2 * k) == 0));
}