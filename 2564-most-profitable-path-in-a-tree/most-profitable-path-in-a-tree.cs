public class Solution
{
    public int MostProfitablePath(int[][] edges, int bob, int[] amount)
    {
        var tree = new Tree(edges);
        var bobPath = GetBobPath(tree, bob);

        var time = 0;
        var current = 0;
        var result = int.MinValue;

        var onEnter = (int node) =>
        {
            current += GetReward(node, time++);
            if (tree.IsLeaf(node))
                result = Math.Max(result, current);

            return false;
        };

        var onLeave = (int node) =>
        {
            current -= GetReward(node, --time);
        };

        tree.Dfs(0, onEnter, onLeave);
        return result;

        int GetReward(int node, int time)
        {
            if (!bobPath.TryGetValue(node, out var bobTime))
                return amount[node];

            if (bobTime < time)
                return 0;
            else if (bobTime == time)
                return amount[node] / 2;
            else
                return amount[node];
        }
    }

    public Dictionary<int, int> GetBobPath(Tree tree, int bob)
    {
        var path = new Dictionary<int, int>();
        var depth = 0;

        var onEnter = (int node) =>
        {
            path.Add(node, depth++);
            return node == 0;
        };

        var onLeave = (int node) =>
        {
            path.Remove(node);
            depth -= 1;
        };

        tree.Dfs(bob, onEnter, onLeave);
        return path;                
    }
}

public class Tree
{
    Dictionary<int, List<int>> dict = new();

    public Tree(int[][] edges)
    {
        foreach (var edge in edges)
        {
            var a = edge[0];
            var b = edge[1];

            dict.TryAdd(a, new());
            dict.TryAdd(b, new());

            dict[a].Add(b);
            dict[b].Add(a);
        }
    }

    public bool IsLeaf(int node) => node != 0 && dict[node].Count == 1;

    public bool Dfs(
        int node,
        Func<int, bool> onEnter,
        Action<int> onLeave,
        int? parent = null)
    {
        if (onEnter(node) is true)
            return true;

        foreach (var next in dict[node])
        {
            if (next == parent)
                continue;

            if (Dfs(next, onEnter, onLeave, node))
                return true;
        }

        onLeave(node);
        return false;
    }
}