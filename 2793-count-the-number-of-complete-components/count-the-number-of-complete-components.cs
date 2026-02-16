public class Solution
{
    public int CountCompleteComponents(int n, int[][] edges)
    {
        var result = 0;
        var roots = new int[n];
        var vertices = new int[n];
        var connections = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            vertices[i] = 1;
            connections[i] = 0;
        }

        foreach (var edge in edges)
        {
            Union(edge[0], edge[1]);
        }
        
        for (var i = 0; i < n; i++)
        {
            if (i != Find(roots[i]))
                continue;
            
            var v = vertices[i];
            var c = connections[i];
            if (v * (v - 1) / 2 == c)
                result += 1;
        }

        return result;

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
            {
                connections[root1] += 1;
                return;
            }

            if (vertices[root1] > vertices[root2])
            {
                roots[root2] = root1;
                vertices[root1] += vertices[root2];
                connections[root1] += connections[root2] + 1;
            }
            else
            {
                roots[root1] = root2;
                vertices[root2] += vertices[root1];
                connections[root2] += connections[root1] + 1;
            }
        }
    }
}