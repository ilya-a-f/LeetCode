public class Solution
{
    public long MinSum(int[] nums1, int[] nums2)
    {
        var sum1 = nums1.Sum(num => num == 0 ? 1L : num);
        var sum2 = nums2.Sum(num => num == 0 ? 1L : num);

        if (sum1 < sum2)
            return nums1.Contains(0) ? sum2 : -1;
        
        if (sum2 < sum1)
            return nums2.Contains(0) ? sum1 : -1;
        
        return sum1;
    }
}