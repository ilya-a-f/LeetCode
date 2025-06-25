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

        while (left < right)
        {
            var mid = left + ((right - left) >> 1);

            if (CheckNumber(mid))
                right = mid;
            else
                left = ++mid;
        }

        return left;

        bool CheckNumber(double num)
        {
            var count = 0L;
            
            switch (num)
            {
                case < 0:
                    foreach (var num1 in nums1Neg)
                        count += nums2Pos.Count - nums2Pos.BinarySearch(num2 => 1L * num1 * num2 <= num);

                    foreach (var num2 in nums2Neg)
                        count += nums1Pos.Count - nums1Pos.BinarySearch(num1 => 1L * num1 * num2 <= num);

                    break;

                case > 0:
                    count = nonPositive;

                    foreach (var num1 in nums1Pos)
                        count += nums2Pos.UpperBound(num / num1);

                    foreach (var num1 in nums1Neg)
                        count += nums2Neg.Count - nums2Neg.BinarySearch(num2 => 1L * num1 * num2 <= num);

                    break;

                default:
                    count = nonPositive;
                    break;
            }

            return count >= k;
        }

        (ArraySegment<int>, ArraySegment<int>) SplitArray(int[] nums)
        {
            var i = nums.LowerBound(0);
            var j = nums.UpperBound(0);

            var numsNeg = new ArraySegment<int>(nums, 0, i);
            var numsPos = new ArraySegment<int>(nums, j, nums.Length - j);
            return (numsNeg, numsPos);
        }
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> nums, Predicate<int> predicate)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(nums[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }

    public static int LowerBound(this IList<int> nums, double target)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }

    public static int UpperBound(this IList<int> nums, double target)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] > target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}