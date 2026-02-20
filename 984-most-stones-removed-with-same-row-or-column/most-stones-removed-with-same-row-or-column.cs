public class Solution
{
    public int RemoveStones(int[][] stones)
    {
        var result = 0;
        var n = stones.Length;
        var roots = new int[n];
        var sizes = new int[n];
        var rows = new Dictionary<int, int>();
        var cols = new Dictionary<int, int>();

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;

            if (rows.TryGetValue(stones[i][0], out var row))
                result += Union(i, row) ? 1 : 0;
            else
                rows.Add(stones[i][0], i);

            if (cols.TryGetValue(stones[i][1], out var col))
                result += Union(i, col) ? 1 : 0;
            else
                cols.Add(stones[i][1], i);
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