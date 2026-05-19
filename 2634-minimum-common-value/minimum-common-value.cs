public class Solution
{
    public int GetCommon(int[] nums1, int[] nums2)
    {
        var (i1, i2) = (0, 0);

        while (i1 < nums1.Length && i2 < nums2.Length)
        {
            if (nums1[i1] == nums2[i2])
                return nums1[i1];
            else if (nums1[i1] < nums2[i2])
                i1 += 1;
            else if (nums1[i1] > nums2[i2])
                i2 += 1;
        }

        return -1;
    }
}