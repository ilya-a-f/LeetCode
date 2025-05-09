public class Solution
{
    const char White = '0';
    const char Black = '1';

    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;

        var x1 = BinarySearch(0, x, row =>  RowHasBlack(row));
        var x2 = BinarySearch(x, m, row => !RowHasBlack(row));
        var y1 = BinarySearch(0, y, col =>  ColHasBlack(col));
        var y2 = BinarySearch(y, n, col => !ColHasBlack(col));

        return (x2 - x1) * (y2 - y1);

        bool RowHasBlack(int row)
        {
            for (var col = 0; col < n; col++)
                if (image[row][col] == Black)
                    return true;

            return false;
        }

        bool ColHasBlack(int col)
        {
            for (var row = 0; row < m; row++)
                if (image[row][col] == Black)
                    return true;

            return false;
        }
    }

    public int BinarySearch(int left, int right, Predicate<int> predicate)
    {
        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}