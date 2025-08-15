public class Solution
{
    public int FindLength(int[] nums1, int[] nums2)
    {
        var left = 0;
        var right = Math.Min(nums1.Length, nums2.Length);

        while (left <= right)
        {
            var mid = (left + right) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int len)
        {
            for (var i = 0; i <= nums1.Length - len; i++)
            for (var j = 0; j <= nums2.Length - len; j++)
            {
                var span1 = nums1.AsSpan(i, len);
                var span2 = nums2.AsSpan(j, len);

                if (span1.SequenceEqual(span2))
                    return true;
            }

            return false;
        }
    }
}