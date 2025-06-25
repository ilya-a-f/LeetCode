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
/*
        var q =
            from num1 in nums1
            from num2 in nums2
            let num = 1L * num1 * num2
            orderby num
            select num;
        
        var all = q.ToArray();
        */

        //Console.WriteLine(string.Join(",", all));
        //Console.WriteLine($"min={left} max={right} len1={nums1.Length} len2={nums2.Length}");

        var (nums1Neg, nums1Pos, nums1zero) = SplitArray(nums1);
        var (nums2Neg, nums2Pos, nums2zero) = SplitArray(nums2);

/*
        void Print(int[] nums) => Console.WriteLine("<<" + string.Join(",", nums) + ">>");
        Print(nums1Neg);
        Print(nums1Pos);
        Print(nums2Neg);
        Print(nums2Pos);
        */

        var totalNeg =
            nums1Neg.Length * nums2Pos.Length +
            nums1Pos.Length * nums2Neg.Length;
        
        var totalZero =
            nums1zero * nums2.Length +
            nums2zero * nums1.Length -
            nums1zero * nums2zero;

        //Console.WriteLine($"totalNeg={totalNeg} totalZero={totalZero}");
        //Console.WriteLine($"totalNeg={all.Count(num => num < 0)} totalZero={all.Count(num => num == 0)}");
        return BinarySearch(left, right, CheckNumber);

        bool CheckNumber(long num)
        {
            //var good = all.Count(n => n <= num);
            var bad = num switch
            {
                < 0 => CountInNegative(num),
                > 0 => CountInPositive(num) + totalNeg + totalZero,
                _ => totalNeg + totalZero,
            };


            //Console.WriteLine($"good={good} bad={bad} num={num} cnt={CountInPositive(num)} diff={good - bad}");

            return bad >= k;

            //return all.Count(n => n <= num) >= k;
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
            //return all.Count(n => n > 0 && n <= num);
        }

        (int[], int[], int z) SplitArray(int[] nums)
        {            
            var i = nums.BinarySearch(num => num >= 0);
            var j = nums.BinarySearch(num => num > 0);

            var numsNeg = nums[..i];
            var numsPos = nums[j..];
            //Console.WriteLine($"split array i={i}, j={j} z={j - i}");
            return (numsNeg, numsPos, j - i);
        }
    }

    public static T BinarySearch<T>(T left, T right, Predicate<T> predicate)
        where T :
            IComparisonOperators<T, T, bool>,
            ISubtractionOperators<T, T, T>,
            IAdditionOperators<T, T, T>,
            IDivisionOperators<T, T, T>,
            IShiftOperators<T, int, T>,
            IIncrementOperators<T>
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
}

public static class Extensions
{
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