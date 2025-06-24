public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c)
    {
        var result = 0;
        var nums = new List<int>();

        for (var j = 0; j < arr.Length; j++)
        {
            for (var k = j + 1; k < arr.Length; k++)
            {
                if (Math.Abs(arr[j] - arr[k]) > b)
                    continue;

                var (jLo, jHi) = (arr[j] - a, arr[j] + a);
                var (kLo, kHi) = (arr[k] - c, arr[k] + c);

                var lo = Math.Max(jLo, kLo);
                var hi = Math.Min(jHi, kHi);

                var lowerBound = LowerBound(lo);
                var upperBound = UpperBound(hi);
                result += Math.Max(0, upperBound - lowerBound);
            }

            var insert = UpperBound(arr[j]);
            nums.Insert(insert, arr[j]);
        }

        return result;

        int LowerBound(int num)
        {
            var left = 0;
            var right = nums.Count;

            while (left < right)
            {
                var mid = left + (right - left) / 2;
                if (nums[mid] >= num)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }

        int UpperBound(int num)
        {
            var left = 0;
            var right = nums.Count;

            while (left < right)
            {
                var mid = left + (right - left) / 2;
                if (nums[mid] > num)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }
    }
}