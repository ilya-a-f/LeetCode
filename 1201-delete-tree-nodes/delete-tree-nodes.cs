public class Solution
{
    public int DeleteTreeNodes(int nodes, int[] parent, int[] value)
    {
        var children = Enumerable.Range(0, nodes).ToLookup(i => parent[i]);
        return Dfs(0).Count;

        (int Count, int Sum) Dfs(int node)
        {
            var subtreeCount = 1;
            var subtreeSum = value[node];

            foreach (var child in children[node])
            {
                var (count, sum) = Dfs(child);
                subtreeCount += count;
                subtreeSum += sum;
            }

            if (subtreeSum == 0)
                subtreeCount = 0;

            return (subtreeCount, subtreeSum);
        }
    }
}