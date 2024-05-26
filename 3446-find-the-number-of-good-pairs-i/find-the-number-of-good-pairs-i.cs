public class Solution
{
    public int NumberOfPairs(int[] nums1, int[] nums2, int k) =>
        nums1.Sum(num1 => nums2.Count(num2 => num1 % (num2 * k) == 0));
}