public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c)
    {
        var result = 0;
        var nums = new List<int>(arr.Length);

        for (var j = 0; j < arr.Length; j++)
        {
            for (var k = j + 1; k < arr.Length; k++)
            {
                if (Math.Abs(arr[j] - arr[k]) > b)
                    continue;

                var numLo = Math.Max(arr[j] - a, arr[k] - c);
                var numHi = Math.Min(arr[j] + a, arr[k] + c);
                var beg = nums.LowerBound(numLo);
                var end = nums.UpperBound(numHi);
                result += Math.Max(0, end - beg);
            }

            var insertAt = nums.UpperBound(arr[j]);
            nums.Insert(insertAt, arr[j]);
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
            var mid = left + (right - left) / 2;
            if (nums[mid] >= num)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }

    public static int UpperBound(this IList<int> nums, int num)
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