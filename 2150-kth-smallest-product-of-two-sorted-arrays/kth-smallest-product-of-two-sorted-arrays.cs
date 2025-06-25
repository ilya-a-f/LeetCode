public class Solution
{
    public long KthSmallestProduct(int[] nums1, int[] nums2, long k)
    {
        var nums = new long[]
        {
            1L * nums1[ 0] * nums2[ 0],
            1L * nums1[ 0] * nums2[^1],
            1L * nums1[^1] * nums2[ 0],
            1L * nums1[^1] * nums2[^1],
        };

        var left = nums.Min();
        var right = nums.Max();

        var (nums1Neg, nums1Pos) = SplitArray(nums1);
        var (nums2Neg, nums2Pos) = SplitArray(nums2);

        var nonPositive = nums1.Length * nums2.Length
            - nums1Neg.Count * nums2Neg.Count
            - nums1Pos.Count * nums2Pos.Count;

        return Extensions.BinarySearch(left, right, CheckNumber);

        bool CheckNumber(long num)
        {
            var bad = num switch
            {
                < 0 => CountInNegative(num),
                > 0 => CountInPositive(num) + nonPositive,
                _ => nonPositive,
            };

            return bad >= k;
        }

        long CountInNegative(long num)
        {
            var count = 0L;
            foreach (var num1 in nums1Neg)
                count += nums2Pos.Count - nums2Pos.BinarySearch(num2 => 1L * num1 * num2 <= num);
            
            foreach (var num2 in nums2Neg)
                count += nums1Pos.Count - nums1Pos.BinarySearch(num1 => 1L * num1 * num2 <= num);
;
            return count;            
        }

        long CountInPositive(long num)
        {
            var count = 0L;
            foreach (var num1 in nums1Pos)
                count += nums2Pos.BinarySearch(num2 => 1L * num1 * num2 > num);;

            foreach (var num1 in nums1Neg)
                count += nums2Neg.Count - nums2Neg.BinarySearch(num2 => 1L * num1 * num2 <= num);

            return count;
        }

        (ArraySegment<int>, ArraySegment<int>) SplitArray(int[] nums)
        {            
            var i = nums.BinarySearch(num => num >= 0);
            var j = nums.BinarySearch(num => num > 0);

            var numsNeg = new ArraySegment<int>(nums)[..i];
            var numsPos = new ArraySegment<int>(nums)[j..];
            return (numsNeg, numsPos);
        }
    }
}

public static class Extensions
{
    public static long BinarySearch(long left, long right, Predicate<long> predicate)
    {
        while (left < right)
        {
            var mid = left + ((right - left) >> 1);

            if (predicate(mid))
                right = mid;
            else
                left = ++mid;
        }

        return left;
    }

    public static int BinarySearch(this IList<int> nums, Predicate<int> predicate)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + ((right - left) >> 1);

            if (predicate(nums[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}