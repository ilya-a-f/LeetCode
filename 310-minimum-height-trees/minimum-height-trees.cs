public class Solution
{
    public IList<int> FindMinHeightTrees(int n, int[][] edges)
    {
        var indegree = BuildIndegreeArr();
        var adj = BuildAdjacencyArr();
        var curr = new List<int>();
        var next = new List<int>();

        for (var i = 0; i < n; i++)
        {
            if (indegree[i] <= 1)
                next.Add(i);
        }

        while (next.Count > 0)
        {
            curr.Clear();
            (curr, next) = (next, curr);

            for (var i = 0; i < curr.Count; i++)
            {
                foreach (var nextNode in adj[curr[i]])
                {
                    if (--indegree[nextNode] == 1)
                        next.Add(nextNode);
                }
            }
        }

        return curr;

        int[] BuildIndegreeArr()
        {
            var indegree = new int[n];

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                indegree[b] += 1;
                indegree[a] += 1;
            }

            return indegree;
        }

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[n][];
            var degree = new int[n];

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                degree[a] += 1;
                degree[b] += 1;
            }

            for (var i = 0; i < arr.Length; i++)
            {
                var n = degree[i];
                arr[i] = new int[n];
            }

            Array.Clear(degree);

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                arr[a][degree[a]++] = b;
                arr[b][degree[b]++] = a;
            }

            return arr;
        }        
    }
}