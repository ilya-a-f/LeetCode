public class Solution
{
    public int CountIslands(int[][] grid, int k)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        
        // Use int[] instead of long[] to save memory (store remainder only)
        var roots = new int[m * n];
        var sizes = new int[m * n];
        var remainder = new int[m * n];

        for (var row = 0; row < m; row++)
        {
            for (var col = 0; col < n; col++)
            {
                if (grid[row][col] <= 0)
                    continue;

                var index = row * n + col;
                
                // Initialize new island set
                roots[index] = index;
                sizes[index] = 1;
                remainder[index] = grid[row][col] % k; // Store modulo directly

                if (remainder[index] == 0)
                    result += 1;

                // Attempt Union with top neighbor
                if (row > 0 && grid[row - 1][col] > 0)
                    Union(index, index - n);

                // Attempt Union with left neighbor
                if (col > 0 && grid[row][col - 1] > 0)
                    Union(index, index - 1);
            }
        }

        return result;

        // Optimization: Iterative Find avoids recursion stack overflow risks
        int Find(int x)
        {
            int root = x;
            while (roots[root] != root)
                root = roots[root];

            // Path compression
            while (x != root)
            {
                int next = roots[x];
                roots[x] = root;
                x = next;
            }
            return root;
        }

        void Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return;

            // Remove counts for the two separate sets before merging
            if (remainder[root1] == 0) result -= 1;
            if (remainder[root2] == 0) result -= 1;

            // Union by size (balance the tree)
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);

            roots[root2] = root1;
            sizes[root1] += sizes[root2];
            
            // Update remainder using modulo arithmetic: (a + b) % k
            remainder[root1] = (remainder[root1] + remainder[root2]) % k;

            // Add count for the new merged set
            if (remainder[root1] == 0) result += 1;
        }
    }
}