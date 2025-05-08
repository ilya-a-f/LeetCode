public class Solution
{
    public int MinArea(char[][] image, int x, int y)
    {
        var m = image.Length;
        var n = image[0].Length;        

        var top = BinarySearch(0, x, row => RowHas1(row));
        var bottom = BinarySearch(x, m, row => !RowHas1(row));
        var left = BinarySearch(0, y, col => ColHas1(col));
        var right = BinarySearch(y, n, col => !ColHas1(col));

        return (right - left) * (bottom - top);

        bool RowHas1(int row)
        {
            for (var col = 0; col < n; col++)
                if (image[row][col] == '1')
                    return true;
            
            return false;
        }

        bool ColHas1(int col)
        {
            for (var row = 0; row < m; row++)
                if (image[row][col] == '1')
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