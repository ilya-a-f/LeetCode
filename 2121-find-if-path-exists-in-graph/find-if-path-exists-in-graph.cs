public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var roots = Enumerable.Range(0, n).ToArray();
        var ranks = Enumerable.Repeat(1, n).ToArray();

        foreach (var edge in edges)
        {
            Union(edge[0], edge[1]);

            if (Find(source) == Find(destination))
                return true;
        }

        return Find(source) == Find(destination);

        int Find(int x)
        {
            if (roots[x] == x)
                return x;

            return roots[x] = Find(roots[x]);
        }

        bool Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return false;

            if (ranks[root1] > ranks[root2])
                roots[root2] = root1;
            else if (ranks[root1] < ranks[root2])
                roots[root1] = root2;
            else
            {
                roots[root1] = root2;
                ranks[root2] += 1;
            }

            return true;
        }
    }
}