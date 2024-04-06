public class Solution
{
    public int[] Intersect(int[] nums1, int[] nums2)
    {
        Array.Sort(nums1);
        Array.Sort(nums2);

        var result = new List<int>();

        for (var beg1 = 0; beg1 < nums1.Length;)
        {
            var curr = nums1[beg1];

            // var beg1 = FindIndex(nums1, num => num >= curr);
            var end1 = FindIndex(nums1, num => num >  curr);
            var beg2 = FindIndex(nums2, num => num >= curr);            
            var end2 = FindIndex(nums2, num => num >  curr);

            var count = Math.Min(end1 - beg1, end2 - beg2);
            var elems = Enumerable.Repeat(curr, count);
            result.AddRange(elems);

            beg1 = end1;
        }

        return result.ToArray();
    }

    public int FindIndex(int[] nums, Predicate<int> predicate)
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