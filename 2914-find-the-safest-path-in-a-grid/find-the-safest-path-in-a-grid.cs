public class Solution
{
    public int MaximumSafenessFactor(IList<IList<int>> grid)
    {
        var left = 0;
        var right = int.MaxValue;
        var distances = CalcDistances(grid);
        /*
        Console.WriteLine(CheckSafenessFactor(0, distances));

        return 0;
*/

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var res = CheckSafenessFactor(mid, distances);
            //Console.WriteLine($"left={left} right={right} mid={mid} res={res}");
            if (res)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;
    }

    public bool CheckSafenessFactor(int factor, int[][] distances)
    {
        var n = distances.Length;
        //Console.WriteLine(n);
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));

        while (queue.Any())
        {
            var (i, j) = queue.Dequeue();

            if (i < 0 || i == n || j < 0 || j == n)
                continue;

            if (distances[i][j] < factor)
                continue;

            if (!visited.Add((i, j)))
                continue;            
    
            if (i == n - 1 && j == n - 1)
                return true;

            queue.Enqueue((i + 1, j));
            queue.Enqueue((i - 1, j));
            queue.Enqueue((i, j + 1));
            queue.Enqueue((i, j - 1));
        }

        return false;
    }

    public int[][] CalcDistances(IList<IList<int>> grid)
    {
        var n = grid.Count;
        var distances = new int[n][];

        foreach (ref var d in distances.AsSpan())
            d = Enumerable.Repeat(int.MaxValue, n).ToArray();

        var queue = new Queue<(int i, int j, int d)>();

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
            if (grid[i][j] == 1)
                queue.Enqueue((i, j, 0));

        while (queue.Any())
        {
            var (i, j, dist) = queue.Dequeue();
            if (i >= 0 && i < n && j >= 0 && j < n && distances[i][j] > dist)
            {
                distances[i][j] = dist++;
                queue.Enqueue((i + 1, j, dist));
                queue.Enqueue((i - 1, j, dist));
                queue.Enqueue((i, j + 1, dist));
                queue.Enqueue((i, j - 1, dist));
            }
        }

        foreach (var d in distances)
        {
            Console.WriteLine(string.Join(", ", d));
        }

        return distances;
    }
}