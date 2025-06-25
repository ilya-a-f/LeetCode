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

        var (nums1Neg, nums1Pos, nums1zero) = SplitArray(nums1);
        var (nums2Neg, nums2Pos, nums2zero) = SplitArray(nums2);

        var totalNeg =
            nums1Neg.Length * nums2Pos.Length +
            nums1Pos.Length * nums2Neg.Length;
        
        var totalZero =
            nums1zero * nums2.Length +
            nums2zero * nums1.Length -
            nums1zero * nums2zero;

        return Extensions.BinarySearch(left, right, CheckNumber);

        bool CheckNumber(long num)
        {
            var bad = num switch
            {
                < 0 => CountInNegative(num),
                > 0 => CountInPositive(num) + totalNeg + totalZero,
                _ => totalNeg + totalZero,
            };

            return bad >= k;
        }

        long CountInNegative(long num)
        {
            var count = 0L;
            count += nums1Neg.Sum(num1 => nums2Pos.Length - nums2Pos.BinarySearch(num2 => 1L * num1 * num2 <= num));
            count += nums2Neg.Sum(num1 => nums1Pos.Length - nums1Pos.BinarySearch(num2 => 1L * num1 * num2 <= num));
            return count;            
        }

        long CountInPositive(long num)
        {
            var count = 0L;
            foreach (var num1 in nums1Pos)
            {
                var i = nums2Pos.BinarySearch(num2 => 1L * num1 * num2 > num);
                count += i;
            }

            foreach (var num1 in nums1Neg)
            {
                var i = nums2Neg.BinarySearch(num2 => 1L * num1 * num2 <= num);
                count += nums2Neg.Length - i;
            }

            return count;
        }

        (int[], int[], int z) SplitArray(int[] nums)
        {            
            var i = nums.BinarySearch(num => num >= 0);
            var j = nums.BinarySearch(num => num > 0);

            var numsNeg = nums[..i];
            var numsPos = nums[j..];
            return (numsNeg, numsPos, j - i);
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