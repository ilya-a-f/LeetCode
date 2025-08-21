public class Solution
{
    public int MaximumWhiteTiles(int[][] tiles, int carpetLen)
    {
        Array.Sort(tiles, (a, b) => a[0] - b[0]);
        var result = 0;
        var covered = 0;

        for (int i = 0, j = 0; i < tiles.Length; i++)
        {
            var left = tiles[i][0];
            var right = tiles[i][1];
            covered += right - left + 1;

            for (; tiles[j][1] <= right - carpetLen; j++)
                covered -= tiles[j][1] - tiles[j][0] + 1;

            var uncovered = Math.Max(0, right - carpetLen - tiles[j][0] + 1);
            result = Math.Max(result, covered - uncovered);
        }

        return result;
    }
}