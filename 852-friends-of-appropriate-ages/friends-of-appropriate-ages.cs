public class Solution
{
    public int NumFriendRequests(int[] ages)
    {
        Array.Sort(ages);

        //Console.WriteLine(string.Join(", ", ages));

        return ages.Sum(x =>
        {
            var end = BinarySearch(ages, y => y > x);
            var beg = BinarySearch(ages, y => y > 0.5 * x + 7);
            //Console.WriteLine($"x={x} beg={beg} end={end} +res={end - beg - 1}");
            return Math.Max(end - beg - 1, 0);
        });
    }

    public int BinarySearch(int[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(arr[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}