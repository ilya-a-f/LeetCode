public class Solution
{
    public record Stone(int X, int Y)
    {
        public Stone(int[] points) : this(points[0], points[1]) { }
    };

    public int RemoveStones(int[][] stones)
    {
        var roots = new Dictionary<Stone, Stone>();
        var sizes = new Dictionary<Stone, int>();
        var rows = new Dictionary<int, Stone>();
        var cols = new Dictionary<int, Stone>();
        var result = 0;

        foreach (var points in stones)
        {
            var stone = new Stone(points);
            roots[stone] = stone;
            sizes[stone] = 1;

            if (rows.TryGetValue(stone.Y, out var row))
                result += Union(stone, row) ? 1 : 0;
            else
                rows[stone.Y] = stone;

            if (cols.TryGetValue(stone.X, out var col))
                result += Union(stone, col) ? 1 : 0;
            else
                cols[stone.X] = stone;
        }

        return result;

        Stone Find(Stone stone)
        {
            if (roots[stone] != stone)
                roots[stone] = Find(roots[stone]);
            
            return roots[stone];
        }

        bool Union(Stone stone1, Stone stone2)
        {
            var root1 = Find(stone1);
            var root2 = Find(stone2);

            if (root1 == root2)
                return false;
            
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);

            sizes[root1] += sizes[root2];
            roots[root2] = root1;
            return true;
        }
    }
}