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

        public bool Enter(int bobTime, int node, bool isLeaf)
        {
            Path.Add(node, bobTime);
            return node == Tree.Root;
        }

        public void Leave(int bobTime, int node, bool isLeaf)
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

        public bool Enter(int aliceTime, int node, bool isLeaf)
        {
            curProfit += GetProfit(aliceTime, node);
            if (MaxProfit < curProfit && isLeaf)
                MaxProfit = curProfit;

            return false;
        }

        public void Leave(int aliceTime, int node, bool isLeaf)
        {
            curProfit -= GetProfit(aliceTime, node);
        }

        public int GetProfit(int aliceTime, int node)
        {
            var bobTime = bobPath.GetValueOrDefault(node, int.MaxValue);

            return (bobTime - aliceTime) switch
            {
                  0 => amount[node] / 2,
                > 0 => amount[node],
                < 0 => 0,
            };
        }
    }
}

public class Tree
{
    public const int Root = 0;

    public interface IVisitor
    {
        bool Enter(int time, int node, bool isLeaf);
        void Leave(int time, int node, bool isLeaf);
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

    public bool Dfs(IVisitor visitor, int node = Root, int? parent = null, int time = 0)
    {
        var isLeaf = dict[node].Count == 1 && node != Tree.Root;

        if (visitor.Enter(time, node, isLeaf))
            return true;

        foreach (var next in dict[node])
        {
            if (next == parent)
                continue;

            if (Dfs(visitor, next, node, time + 1))
                return true;
        }

        visitor.Leave(time, node, isLeaf);
        return false;
    }
}