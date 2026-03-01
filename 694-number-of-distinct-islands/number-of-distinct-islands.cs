// 'using static CollectionsMarshal' no longer needed — dictionary eliminated entirely
public class Solution
{
    public int NumDistinctIslands(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];
        var codes = new int[m * n]; // zero-initialized by default; 0 is the correct base code for a single cell

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0)
                continue;

            var index = i * n + j;
            roots[index] = index;
            sizes[index] = 1;
            // codes[index] = 0 removed — redundant; C# zero-initializes int arrays

            if (i > 0 && grid[i - 1][j] == 1)
                Union(index - n, index);

            if (j > 0 && grid[i][j - 1] == 1)
                Union(index - 1, index);
        }

        // Defer deduplication: one O(m·n) pass to collect each root's final shape code
        var distinctCodes = new HashSet<int>();
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0) continue;
            var index = i * n + j;
            if (Find(index) == index) // only roots carry the authoritative island shape code
                distinctCodes.Add(codes[index]);
        }

        return distinctCodes.Count;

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
            // Merge sub-island codes + translation-invariant offset; no dictionary bookkeeping needed
            codes[root1] = HashCode.Combine(codes[root1], codes[root2], root1 - root2);
        }
    }
}