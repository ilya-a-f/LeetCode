public class Solution
{
    public int LargestOverlap(int[][] img1, int[][] img2)
    {
        var result = 0;
        var n = img1.Length;

        for (var dr = -n - 1; dr <= n; dr++)
        for (var dc = -n - 1; dc <= n; dc++)
        {
            var current = 0;

            for (var row = 0; row < n; row++)
            for (var col = 0; col < n; col++)
            {
                var p1 = Get(img1, row, col, dr, dc);
                var p2 = Get(img2, row, col, 0, 0);
                current += p1 & p2;
            }

            result = Math.Max(result, current);
        }

        return result;

        int Get(int[][] img, int row, int col, int dr, int dc) =>
            row + dr >= 0 && row + dr < n &&
            col + dc >= 0 && col + dc < n ?
            img[row + dr][col + dc] : 0;
    }
}