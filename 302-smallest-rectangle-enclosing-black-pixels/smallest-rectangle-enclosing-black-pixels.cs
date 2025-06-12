public class Solution
{
    const char White = '0';
    const char Black = '1';

    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;

        var Column = (int col) => image.Select(row => row[col]);

        var x1 = BinarySearch(0, x, row =>  image[row].Contains(Black));
        var x2 = BinarySearch(x, m, row => !image[row].Contains(Black));
        var y1 = BinarySearch(0, y, col =>  Column(col).Contains(Black));
        var y2 = BinarySearch(y, n, col => !Column(col).Contains(Black));

        return (x2 - x1) * (y2 - y1);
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