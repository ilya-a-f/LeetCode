public class Solution
{
    const int Land = 0;
    const int Water = 1;

    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int[][] HighestPeak(int[][] isWater)
    {
        var m = isWater.Length;
        var n = isWater[0].Length;
        var result = new int[m][];
        var queue = new Queue<(int, int)>();

        for (var i = 0; i < m; i++)
        {
            result[i] ??= new int[n];

        
        for (var j = 0; j < n; j++)
        {
            
            result[i][j] = int.MaxValue;

            if (isWater[i][j] == Water)
            {
                queue.Enqueue((i, j));
                result[i][j] = 0;
            }
        }}

        for (var height = 1; queue.Any(); height++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in Steps)
            {
                var row = r + dr;
                var col = c + dc;

                if (row >= 0 && row < m &&
                    col >= 0 && col < n &&
                    result[row][col] > height)
                {
                    result[row][col] = height;
                    queue.Enqueue((row, col));
                }
            }
        }

        return result;
    }
}