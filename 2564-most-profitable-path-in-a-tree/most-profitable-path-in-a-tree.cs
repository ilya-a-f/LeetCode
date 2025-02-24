public class Solution
{
    public int MostProfitablePath(int[][] edges, int bobStart, int[] amount)
    {
        var tree = new Tree(edges, root: 0);
        var bob = new Bob();
        var bobPath = bob.GetBobPath(tree, bobStart);
        var alice = new Alice(bobPath, amount);
        var result = alice.GetAlicePathReward(tree);
        return result;
    }
}

public class Bob : Tree.IVisitor
{
    Dictionary<int, int> path = new();
    int depth = 0;

    public bool OnEnter(int node, bool isLeaf)
    {
        path.Add(node, depth++);
        return node == 0;
    }

    public void OnLeave(int node)
    {
        path.Remove(node);
        depth -= 1;
    }

    public Dictionary<int, int> GetBobPath(Tree tree, int bob)
    {
        tree.Dfs(bob, this);
        return path;                
    }
}

public class Alice : Tree.IVisitor
{
    int time = 0;
    int current = 0;
    int result = int.MinValue;
    Dictionary<int, int> bobPath;
    int[] amount;

    public Alice(Dictionary<int, int> bobPath, int[] amount)
    {
        this.bobPath = bobPath;
        this.amount = amount;
    }

    public bool OnEnter(int node, bool isLeaf)
    {
        current += GetReward(node, time++);
        if (isLeaf)
            result = Math.Max(result, current);

        return false;
    }

    public void OnLeave(int node)
    {
        current -= GetReward(node, --time);
    }

    public int GetReward(int node, int time)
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

    public int GetAlicePathReward(Tree tree)
    {
        tree.Dfs(0, this);
        return result;
    }
}

public class Tree
{
    public interface IVisitor
    {
        bool OnEnter(int node, bool isLeaf);
        void OnLeave(int node);
    }

    int root;
    Dictionary<int, List<int>> dict = new();

    public Tree(int[][] edges, int root)
    {
        this.root = root;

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

    public bool Dfs(int node, IVisitor visitor, int? parent = null)
    {
        var isLeaf = dict[node].Count == 1 && node != 0;

        if (visitor.OnEnter(node, isLeaf))
            return true;

        foreach (var next in dict[node])
        {
            if (next == parent)
                continue;

            if (Dfs(next, visitor, node))
                return true;
        }

        visitor.OnLeave(node);
        return false;
    }
}