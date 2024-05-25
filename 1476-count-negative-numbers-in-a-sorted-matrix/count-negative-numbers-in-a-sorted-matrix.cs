public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        return grid.Sum(row =>
            row.Length - BinarySearch(row, int.IsNegative));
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