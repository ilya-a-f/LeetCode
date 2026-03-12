public class Solution
{
    const int Root = 0;

    public int DeleteTreeNodes(int nodes, int[] parent, int[] value)
    {
        var children = Enumerable.Range(0, nodes).ToLookup(i => parent[i]);
        return Dfs(Root).Remaining;

        (int Remaining, int Sum) Dfs(int node)
        {
            var remaining = 1;
            var sum = value[node];

            foreach (var child in children[node])
            {
                var subtree = Dfs(child);
                remaining += subtree.Remaining;
                sum += subtree.Sum;
            }

            if (sum == 0)
                remaining = 0;

            return (remaining, sum);
        }
    }
}