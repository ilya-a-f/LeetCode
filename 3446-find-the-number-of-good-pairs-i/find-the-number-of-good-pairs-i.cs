public class Solution
{
    public int NumberOfPairs(int[] nums1, int[] nums2, int k) =>
    (
        from num1 in nums1
        from num2 in nums2
        where num1 % (num2 * k) == 0
        select (num1, num2)
    ).Count();
}