using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int NumDistinctIslands(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];
        var codes = new int[m * n];
        var islands = new Dictionary<int, int>();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0)
                continue;

            var index = i * n + j;
            roots[index] = index;
            sizes[index] = 1;

            var code = codes[index] = int.MinValue;
            islands[code] = islands.GetValueOrDefault(code) + 1;

            if (i > 0 && grid[i - 1][j] == 1)
                Union(index - n, index);

            if (j > 0 && grid[i][j - 1] == 1)
                Union(index - 1, index);
        }

        return islands.Count;
 
        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);

            return roots[x];
        }

        void Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return;
  
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);

            CalculateHashCodes(root1, root2);
            sizes[root1] += sizes[root2];
            roots[root2] = root1;
        }

        void CalculateHashCodes(int root1, int root2)
        {
            var code1 = codes[root1];
            var code2 = codes[root2];

            if (--islands[code1] == 0)
                islands.Remove(code1);

            if (--islands[code2] == 0)
                islands.Remove(code2);

            var code = codes[root1] = HashCode.Combine(
                code1, code2, root1 - root2);

            islands[code] = islands.GetValueOrDefault(code) + 1;
        }
    }
}