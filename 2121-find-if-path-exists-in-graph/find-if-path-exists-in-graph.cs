public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgeRoots = new int[n];
        var ranks = new int[n];
        for (var i = 0; i < n; i++)
        {
            edgeRoots[i] = i;
        }

        foreach (var edge in edges)
        {
            Union(edge[0], edge[1]);
        }

        return Find(source) == Find(destination);

        int Find(int edge)
        {
            while (edge != edgeRoots[edge])
            {
                edgeRoots[edge] = edgeRoots[edgeRoots[edge]];
                edge = edgeRoots[edge];
            }

            return edge;
        }

        void Union(int firstEdge, int secondEdge)
        {
            var firstRoot = Find(firstEdge);
            var secondRoot = Find(secondEdge);
            if (firstRoot != secondRoot)
            {
                var firstRank = ranks[firstRoot];
                var secondRank = ranks[secondRoot];
                if (firstRank > secondRank)
                {
                    edgeRoots[secondRoot] = firstRoot;
                }
                else if (secondRank > firstRank)
                {
                    edgeRoots[firstRoot] = secondRoot;
                }
                else
                {
                    edgeRoots[secondRoot] = firstRoot;
                    ranks[firstRoot]++;
                }
            }
        }
    }
}