public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;
        var result = new int[n];

        // --- Build CSR adjacency ---
        // Instead of List<(int,int)>[], use flat arrays + offsets
        // adjNode/adjWeight[offsets[v]..offsets[v+1]] = neighbors of v
        var degree = new int[n];
        foreach (var e in edges) { degree[e[0]]++; degree[e[1]]++; }

        var offsets = new int[n + 1];
        for (var i = 0; i < n; i++)
            offsets[i + 1] = offsets[i] + degree[i];

        var adjNode   = new int[edges.Length * 2];
        var adjWeight = new int[edges.Length * 2];

        var fill = new int[n];          // write cursors per node
        Array.Copy(offsets, fill, n);

        foreach (var e in edges)
        {
            int a = e[0], b = e[1], w = e[2];
            adjNode[fill[a]] = b; adjWeight[fill[a]++] = w;
            adjNode[fill[b]] = a; adjWeight[fill[b]++] = w;
        }

        // --- Pre-allocate manual DFS stack (each node pushed at most once → size n is enough) ---
        // Three parallel arrays instead of Stack<(int,int,int)>
        var sNode   = new int[n];
        var sParent = new int[n];
        var sDist   = new int[n];

        for (var root = 0; root < n; root++)
        {
            int lo = offsets[root], hi = offsets[root + 1];
            if (hi - lo == 1) continue;

            var sum = 0;
            for (var ei = lo; ei < hi; ei++)
            {
                // Seed the stack with this neighbor
                sNode[0]   = adjNode[ei];
                sParent[0] = root;
                sDist[0]   = adjWeight[ei];
                var top = 1;
                var count = 0;

                while (top > 0)
                {
                    var node   = sNode[--top];
                    var parent = sParent[top];
                    var dist   = sDist[top];

                    if (dist % signalSpeed == 0) count++;

                    // Iterate over neighbors via CSR offsets — sequential array reads
                    for (int ci = offsets[node], end = offsets[node + 1]; ci < end; ci++)
                    {
                        if (adjNode[ci] == parent) continue;
                        sNode[top]   = adjNode[ci];
                        sParent[top] = node;
                        sDist[top++] = dist + adjWeight[ci];
                    }
                }

                result[root] += count * sum;
                sum += count;
            }
        }

        return result;
    }
}