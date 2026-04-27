public class Solution
{
    public int NumberOfNodes(int n, int[] queries)
    {
        var nodes = new int[n + 1];

        foreach (var query in queries)
            nodes[query] += 1;

        return Dfs(node: 1, flips: 0);

        int Dfs(int node, int flips)
        {
            if (node > n)
                return 0;

            flips += nodes[node];
            var left = Dfs(node * 2, flips);
            var right = Dfs(node * 2 + 1, flips);
            return left + right + flips % 2;
        }
    }
}