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
            var total = 1;
            var isGood = true;
            var prevSize = -1; // plain int sentinel: subtree sizes are always ≥ 1, so -1 is safe

            foreach (var child in adj[current])
            {
                if (child != parent)
                {
                    var size = SubtreeSize(child, current);
                    isGood &= prevSize < 0 || prevSize == size; // skip comparison on first child
                    prevSize = size;
                    total += size;
                }
            }

            if (isGood)
                result += 1;

            return total;
        }

        int[][] BuildAdjacencyList()
        {
            var n = edges.Length + 1;
            var degree = new int[n]; // pre-count degrees for exact-size allocation

            foreach (var edge in edges)
            {
                degree[edge[0]]++;
                degree[edge[1]]++;
            }

            var adj = new int[n][];
            for (var i = 0; i < n; i++)
                adj[i] = new int[degree[i]]; // exact capacity: no growth copies, no wasted slots

            Array.Clear(degree, 0, n); // reuse degree[] as per-node insertion cursor
            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a][degree[a]++] = b;
                adj[b][degree[b]++] = a;
            }

            return adj;
        }
    }
}