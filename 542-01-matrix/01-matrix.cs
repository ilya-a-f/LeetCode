public class Solution
{
    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int[][] UpdateMatrix(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var result = new int[m][];
        var queue = new Queue<(int, int)>();

        for (var i = 0; i < m; i++)
        {
            result[i] = new int[n];
            Array.Fill(result[i], int.MaxValue);

            for (var j = 0; j < n; j++)
            {
                if (mat[i][j] == 0)
                {
                    result[i][j] = 0;
                    queue.Enqueue((i, j));
                }
            }
        }

        for (var dist = 1; queue.Any(); dist += 1)
        for (var cn = queue.Count; cn > 0; cn--)
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in Steps)
            {
                var row = r + dr;
                var col = c + dc;

                if (row >= 0 && row < m &&
                    col >= 0 && col < n &&
                    result[row][col] > dist)
                {
                    result[row][col] = dist;
                    queue.Enqueue((row, col));
                }
            }
        }

        return result;
    }
}