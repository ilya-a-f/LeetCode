public class Solution
{
    public int NumIslands(char[][] grid)
    {
        var m = grid.Length;
        var n = grid.First().Length;
        var set2d = new DisjointSet2D(m, n);
        var result = 0;

        foreach (var curr in GenerateAllCoords(m, n))
        {
            if (!IsLand(curr, grid))
            {
                continue;
            }

            result += 1;

            if (curr.row + 1 < m)
            {
                var next = new Coords(curr.row + 1, curr.col);
                if (IsLand(next, grid) && set2d.Union(next, curr))
                {
                    result -= 1;
                }
            }

            if (curr.col + 1 < n)
            {
                var next = new Coords(curr.row, curr.col + 1);
                if (IsLand(next, grid) && set2d.Union(next, curr))
                {
                    result -= 1;
                }
            }
        }

        return result;
    }

    private record Coords(int row, int col);

    private static bool IsLand(Coords coords, char[][] grid)
    {
        return grid[coords.row][coords.col] == '1';
    }

    private static IEnumerable<Coords> GenerateAllCoords(int m, int n)
    {
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            yield return new Coords(row, col);
        }
    }

    private class DisjointSet2D
    {
        private Coords[,] parents;

        private Coords this[Coords coords]
        {
            get => parents[coords.row, coords.col];
            set => parents[coords.row, coords.col] = value;
        }

        public DisjointSet2D(int m, int n)
        {
            parents = new Coords[m, n];
            foreach (var coords in GenerateAllCoords(m, n))
            {
                this[coords] = coords;
            }
        }

        public bool Union(Coords p, Coords q)
        {
            p = Find(p);
            q = Find(q);
            this[q] = p;
            return p != q;
        }

        public Coords Find(Coords p)
        {
            if (this[p] != p)
            {
                this[p] = Find(this[p]);
            }

            return this[p];
        }
    }
}