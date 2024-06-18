public class Solution
{
    public int MaxDistance(int[] nums1, int[] nums2)
    {
        var result = 0;
        //Console.WriteLine(string.Join(",", nums1));
        //Console.WriteLine(string.Join(",", nums2));

        for (var i = 0; i < nums1.Length; i++)
        {
            var num1 = nums1[i];
            var j = nums2.BinarySearch(i, num2 => num2 < num1);
            //Console.WriteLine($"i={i} num1={num1} j={j} num2={nums2.ElementAtOrDefault(j)}");
            result = Math.Max(result, j - i - 1);
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, int startFrom, Predicate<T> predicate)
    {
        var left = startFrom;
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