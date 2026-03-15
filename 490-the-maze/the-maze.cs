public class Solution
{
    const int Wall = 1;
    const int Empty = 0;

    static readonly (int, int)[] Directions =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public bool HasPath(int[][] maze, int[] start, int[] destination)
    {
        var m = maze.Length;
        var n = maze[0].Length;
        var visited = new bool[m, n];
        var stack = new Stack<(int, int)>();

        visited[start[0], start[1]] = true;
        stack.Push((start[0], start[1]));

        while (stack.TryPop(out var next))
        {
            foreach (var (dr, dc) in Directions)
            {
                var (r, c) = next;

                while (IsValid(r + dr, c + dc) &&
                    maze[r + dr][c + dc] == Empty)
                {
                    r += dr;
                    c += dc;
                };

                if (visited[r, c])
                    continue;

                Console.WriteLine("here2 ");
                if (r == destination[0] &&
                    c == destination[1])
                    return true;

                Console.WriteLine("here3");

                visited[r, c] = true;
                stack.Push((r, c));
            }
        }

        return false;

        bool IsValid(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n;
    }
}