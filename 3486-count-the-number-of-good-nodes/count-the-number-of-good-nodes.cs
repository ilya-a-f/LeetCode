public class Solution
{
    public int CountGoodNodes(int[][] edges)
    {
        var result = 0;
        var adj = BuildAdjacencyList();
        SubtreeSize(current: 0, parent: -1);
        return result;

        int SubtreeSize(int current, int parent)
        {
            var count = 1;
            var isGood = true;
            var first = null as int?;

            foreach (var child in adj[current])
            {
                if (child != parent)
                {
                    var size = SubtreeSize(child, current);
                    isGood &= (first ?? size) == size;
                    count += size;
                    first = size;
                }
            }

            if (isGood)
                result += 1;

            return count;
        }

        List<int>[] BuildAdjacencyList()
        {
            var n = edges.Length + 1;
            var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a].Add(b);
                adj[b].Add(a);
            }

            return adj;
        }
    }
}