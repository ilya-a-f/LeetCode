public class Solution
{
    public int[] FindRedundantConnection(int[][] edges)
    {
        var n = edges.Length;
        var result = Array.Empty<int>();
        var roots = Enumerable.Range(0, n + 1).ToArray();
        var sizes = Enumerable.Repeat(1, n + 1).ToArray();

        foreach (var edge in edges)
        {
            if (!Union(edge[0], edge[1]))
                result = edge;            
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

            if (sizes[root1] > sizes[root2])
            {
                roots[root2] = root1;
                sizes[root1] += sizes[root2];
            }
            else
            {
                roots[root1] = root2;
                sizes[root2] += sizes[root1];
            }

            return true;
        }
    }
}