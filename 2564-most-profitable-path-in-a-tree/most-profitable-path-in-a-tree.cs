public class Solution
{
    public int MostProfitablePath(int[][] edges, int bobStart, int[] amount)
    {
        var tree = new Tree(edges, root: 0);
        var bob = new Bob();
        tree.Dfs(bobStart, bob);

        var alice = new Alice(bob.Path, amount);
        tree.Dfs(node: 0, alice);
        return alice.Result;
    }
}

public class Bob : Tree.IVisitor
{
    public Dictionary<int, int> Path { get; }= new();
    int depth = 0;

    public bool OnEnter(int node, bool isLeaf)
    {
        Path.Add(node, depth++);
        return node == 0;
    }

    public void OnLeave(int node)
    {
        Path.Remove(node);
        depth -= 1;
    }
}

public class Alice : Tree.IVisitor
{
    int time = 0;
    int current = 0;
    public int Result = int.MinValue;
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
        if (isLeaf && current > Result)
            Result = current;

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