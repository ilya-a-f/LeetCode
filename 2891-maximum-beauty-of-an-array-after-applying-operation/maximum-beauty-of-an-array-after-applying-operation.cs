public class Solution
{
    public int MaximumBeauty(int[] nums, int k)
    {
        Array.Sort(nums);
        //Console.WriteLine(string.Join(", ", nums));

        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var start = i;
            var end = nums.BinarySearch(num => num > nums[i] + 2 * k);
            //Console.WriteLine($"i={i} [{start}, {end}]");
            //var subarr = string.Join(", ", nums[start..end]);
            //Console.WriteLine($"[{start}, {end}] = [{subarr}]");
            result = Math.Max(result, end - start);
        }

        return result;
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