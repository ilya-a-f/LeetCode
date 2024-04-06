public class Solution
{
    public int[] Intersect(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1);
        Array.Sort(nums2);

        var i = 0;
        var result = new List<int>();

        while (i < nums1.Length)
        {
            var current = nums1[i];

            var start1 = BinarySearch(nums1, num => num >= current);
            var start2 = BinarySearch(nums2, num => num >= current);

            var end1 = BinarySearch(nums1, num => num > current);
            var end2 = BinarySearch(nums2, num => num > current);

            var count = Math.Min(end1 - start1, end2 - start2);
            result.AddRange(Enumerable.Repeat(current, count));

            i = end1;
        }

        return result.ToArray();
    }

    public int BinarySearch(int[] nums, Predicate<int> predicate)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(nums[mid]))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}