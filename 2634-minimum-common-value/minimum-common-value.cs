public class Solution
{
    public int GetCommon(int[] nums1, int[] nums2)
    {
        foreach (var num in nums1)
            if (Array.BinarySearch(nums2, num) >= 0)
                return num;

        return -1;
    }
}