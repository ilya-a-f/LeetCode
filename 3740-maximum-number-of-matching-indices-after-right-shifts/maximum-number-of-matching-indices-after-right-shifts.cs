public class Solution
{
    public int MaximumMatchingIndices(int[] nums1, int[] nums2)
    {
        var maxIndices = 0;
        var len = nums1.Length;

        for (var s = 0; s < len; s++)
        {
            var indices = 0;

            for (var i = 0; i < len; i++)
            {
                if (nums1[(i + s) % len] == nums2[i])
                    indices += 1;
            }

            maxIndices = Math.Max(indices, maxIndices);
        }

        return maxIndices;
    }
}