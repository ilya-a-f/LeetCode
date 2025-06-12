public class Solution
{
    const char White = '0';
    const char Black = '1';

    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;

        var x1 = BinarySearch(0, x, row =>  RowContains(row, Black));
        var x2 = BinarySearch(x, m, row => !RowContains(row, Black));
        var y1 = BinarySearch(0, y, col =>  ColContains(col, Black));
        var y2 = BinarySearch(y, n, col => !ColContains(col, Black));

        return (x2 - x1) * (y2 - y1);

        bool RowContains(int row, int color)
        {
            for (var col = 0; col < n; col++)
                if (image[row][col] == color)
                    return true;

            return false;
        }

        bool ColContains(int col, int color)
        {
            for (var row = 0; row < m; row++)
                if (image[row][col] == color)
                    return true;

            return false;
        }
    }

    public int BinarySearch(int min, int max, Predicate<int> predicate)
    {
        while (min < max)
        {
            var mid = min + (max - min) / 2;

            if (predicate(mid))
                max = mid;
            else
                min = mid + 1;
        }

        return min;
    }
}