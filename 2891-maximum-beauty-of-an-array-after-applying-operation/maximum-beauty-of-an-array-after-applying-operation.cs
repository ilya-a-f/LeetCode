public class Solution
{
    public int MaximumBeauty(int[] nums, int k)
    {
        var result = 0;
        Array.Sort(nums);

        return Enumerable.Range(0, nums.Length).Max(i =>
            nums.BinarySearch(num => num > nums[i] + 2 * k) - i);
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Predicate<T> predicate)
    {
        var left = 0;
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