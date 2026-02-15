public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var roots = Enumerable.Range(0, n).ToArray();
        var sizes = Enumerable.Repeat(1, n).ToArray();

        foreach (var edge in edges)
            Union(edge[0], edge[1]);

        return Find(source) == Find(destination);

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
        }
    }
}