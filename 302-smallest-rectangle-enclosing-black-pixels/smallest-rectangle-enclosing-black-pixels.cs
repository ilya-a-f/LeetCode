public class Solution
{
    const char White = '0';
    const char Black = '1';

    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;

        var x1 = BinarySearch(0, x, row =>  RowContainsBlack(row));
        var x2 = BinarySearch(x, m, row => !RowContainsBlack(row));
        var y1 = BinarySearch(0, y, col =>  ColContainsBlack(col));
        var y2 = BinarySearch(y, n, col => !ColContainsBlack(col));

        return (x2 - x1) * (y2 - y1);

        bool RowContainsBlack(int r) => Array.Exists(image[r], c => c == Black);
        bool ColContainsBlack(int c) => Array.Exists(image, r => r[c] == Black);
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