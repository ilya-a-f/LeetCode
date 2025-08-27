public class Solution
{
    public int MaximumMatchingIndices(int[] nums1, int[] nums2)
    {
        var result = 0;
        var indices = 0;
        var len = nums1.Length;

        for (var s = 0; s < len; s++, indices = 0)
        for (var i = 0; i < len; i++)
        {
            if (nums1[(i + s) % len] == nums2[i])
                indices += 1;

            result = Math.Max(result, indices);
        }

        return result;
    }
}