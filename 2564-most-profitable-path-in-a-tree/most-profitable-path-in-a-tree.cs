public class Solution
{
    public int MostProfitablePath(int[][] edges, int bobStart, int[] amount)
    {
        var tree = new Tree(edges);
        var bob = new Bob();
        tree.Dfs(bob, bobStart);

        var aliceStart = 0;
        var alice = new Alice(bob.Path, amount);
        tree.Dfs(alice, aliceStart);
        return alice.MaxProfit;
    }

    public class Bob : Tree.IVisitor
    {
        public Dictionary<int, int> Path { get; } = new();

        public bool OnEnter(int node, int depth, bool isLeaf)
        {
            Path.Add(node, depth);
            return node == 0;
        }

        public void OnLeave(int node, int depth, bool isLeaf)
        {
            Path.Remove(node);
        }
    }

    public class Alice : Tree.IVisitor
    {
        int[] amount;
        int curProfit = 0;
        Dictionary<int, int> bobPath;

        public int MaxProfit { get; private set; } = int.MinValue;

        public Alice(Dictionary<int, int> bobPath, int[] amount)
        {
            this.bobPath = bobPath;
            this.amount = amount;
        }

        public bool OnEnter(int node, int depth, bool isLeaf)
        {
            curProfit += GetProfit(node, depth);
            if (isLeaf && curProfit > MaxProfit)
                MaxProfit = curProfit;

            return false;
        }

        public void OnLeave(int node, int depth, bool isLeaf)
        {
            curProfit -= GetProfit(node, depth);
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
    public interface IVisitor
    {
        bool OnEnter(int node, int depth, bool isLeaf);
        void OnLeave(int node, int depth, bool isLeaf);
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

    public bool Dfs(IVisitor visitor, int node, int? parent = null, int depth = 0)
    {
        var isLeaf = dict[node].Count == 1 && node != 0;

        if (visitor.OnEnter(node, depth, isLeaf))
            return true;

        foreach (var next in dict[node])
        {
            if (next == parent)
                continue;

            if (Dfs(visitor, next, node, depth + 1))
                return true;
        }

        visitor.OnLeave(node, depth, isLeaf);
        return false;
    }
}