public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c)
    {
        var result = 0;
        var n = arr.Length;
        var nums = new List<int>(n);

        for (var j = 0; j < n - 1; j++)
        {
            for (var k = j + 1; k < n; k++)
            {
                if (Math.Abs(arr[j] - arr[k]) <= b)
                {
                    var lo = Math.Max(arr[j] - a, arr[k] - c);
                    var hi = Math.Min(arr[j] + a, arr[k] + c);

                    if (hi >= lo)
                    {
                        var beg = nums.LowerBound(lo);
                        var end = nums.UpperBound(hi);
                        result += end - beg;
                    }
                }
            }

            var at = nums.UpperBound(arr[j]);
            nums.Insert(at, arr[j]);
        }

        return result;
    }
}

public static class Extensions
{
    public static int LowerBound(this IList<int> nums, int num)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = (left + right) / 2;
            if (nums[mid] < num)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    public static int UpperBound(this IList<int> nums, int num)
    {
        var left = 0;
        var right = nums.Count;

        while (left < right)
        {
            var mid = (left + right) / 2;
            if (nums[mid] <= num)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}