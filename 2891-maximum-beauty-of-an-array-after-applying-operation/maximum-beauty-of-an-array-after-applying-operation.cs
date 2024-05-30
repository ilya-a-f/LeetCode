public class Solution
{
    public int MaximumBeauty(int[] nums, int k)
    {
        var index = 0;
        var result = 0;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
        {
            index = nums.BinarySearch(index, num => num > nums[i] + 2 * k);
            result = Math.Max(result, index - i);
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, int start, Predicate<T> predicate)
    {
        var left = start;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}