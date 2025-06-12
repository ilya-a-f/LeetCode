public class Solution
{
    const char White = '0';
    const char Black = '1';

    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;

        bool AnyBlackInRow(int row) =>  image[row].Contains(Black);
        bool AllWhiteInRow(int row) => !image[row].Contains(Black);
        bool AnyBlackInCol(int col) =>  image.Any(row => row[col] == Black);
        bool AllWhiteInCol(int col) => !image.Any(row => row[col] == Black);

        var x1 = BinarySearch(0, x, AnyBlackInRow);
        var x2 = BinarySearch(x, m, AllWhiteInRow);
        var y1 = BinarySearch(0, y, AnyBlackInCol);
        var y2 = BinarySearch(y, n, AllWhiteInCol);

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

    public int BinarySearch(int min, int max, Func<int, bool> predicate)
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