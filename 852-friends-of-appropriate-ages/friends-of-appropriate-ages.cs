public class Solution
{
    public int NumFriendRequests(int[] ages)
    {
        Array.Sort(ages);

        return ages.Sum(x =>
        {
            var i = BinarySearch(ages, y => y > x * 0.5 + 7);
            var j = BinarySearch(ages, y => y > x);
            return Math.Max(j - i - 1, 0);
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