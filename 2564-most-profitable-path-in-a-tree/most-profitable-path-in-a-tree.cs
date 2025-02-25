public class Solution
{
    public int MostProfitablePath(int[][] edges, int bobStart, int[] amount)
    {
        var tree = new Tree(edges);
        var bob = new Bob();
        tree.Dfs(bob, bobStart);

        var alice = new Alice(bob.Path, amount);
        tree.Dfs(alice, Tree.Root);
        return alice.MaxProfit;
    }

    public class Bob : Tree.IVisitor
    {
        // node -> time
        public Dictionary<int, int> Path { get; } = new();

        public bool Enter(int node, int time, bool isLeaf)
        {
            Path.Add(node, time);
            return node == Tree.Root;
        }

        public void Leave(int node, int time, bool isLeaf)
        {
            Path.Remove(node);
        }
    }

    public class Alice : Tree.IVisitor
    {
        int[] amount;
        int curProfit;
        Dictionary<int, int> bobPath;

        public int MaxProfit { get; private set; } = int.MinValue;

        public Alice(Dictionary<int, int> bobPath, int[] amount)
        {
            this.bobPath = bobPath;
            this.amount = amount;
        }

        public bool Enter(int node, int time, bool isLeaf)
        {
            curProfit += GetProfit(node, time);
            if (MaxProfit < curProfit && isLeaf)
                MaxProfit = curProfit;

            return false;
        }

        public void Leave(int node, int time, bool isLeaf)
        {
            curProfit -= GetProfit(node, time);
        }

        public int GetProfit(int node, int time)
        {
            if (bobPath.TryGetValue(node, out var bobTime) && bobTime <= time)
                return bobTime == time ? amount[node] / 2 : 0;
            else
                return amount[node];
        }
    }
}

public class Tree
{
    public const int Root = 0;

    public interface IVisitor
    {
        bool Enter(int node, int time, bool isLeaf);
        void Leave(int node, int time, bool isLeaf);
    }

    Dictionary<int, List<int>> dict = new();

    public Tree(int[][] edges)
    {
        for (var i = 0; i <= edges.Length; i++)
        {
            dict[i] = new();
        }

        foreach (var edge in edges)
        {
            dict[edge[0]].Add(edge[1]);
            dict[edge[1]].Add(edge[0]);
        }
    }

    public bool Dfs(IVisitor visitor, int node, int? parent = null, int time = 0)
    {
        var isLeaf = dict[node].Count == 1 && node != Tree.Root;

        if (visitor.Enter(node, time, isLeaf))
            return true;

        foreach (var next in dict[node])
        {
            if (next == parent)
                continue;

            if (Dfs(visitor, next, node, time + 1))
                return true;
        }

        visitor.Leave(node, time, isLeaf);
        return false;
    }
}