public class Solution
{
    public int RemoveStones(int[][] stones)
    {
        var result = 0;
        var roots = new int[stones.Length];
        var sizes = new int[stones.Length];
        var rows = new Dictionary<int, int>();
        var cols = new Dictionary<int, int>();

        for (var i = 0; i < stones.Length; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
            var x = stones[i][0];
            var y = stones[i][1];

            if (!rows.TryAdd(y, i) && Union(rows[y], i))
                result += 1;

            if (!cols.TryAdd(x, i) && Union(cols[x], i))
                result += 1;
        }

        return result;

        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);

            return roots[x];
        }

        bool Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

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