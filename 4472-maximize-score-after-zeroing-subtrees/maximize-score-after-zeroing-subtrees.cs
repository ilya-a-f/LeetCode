public class Solution
{
    public int MaxScore(int[] parent, int[] op, int[] score)
    {
        var n = parent.Length;
        var minScores = new int[n];
        var children = BuildAdjacencyArr();
        Array.Fill(minScores, int.MaxValue);

        var stack = new Stack<(int, bool)>();
        stack.Push((0, false));

        while (stack.Count > 0)
        {
            var (node, visited) = stack.Pop();
            if (!visited)
            {
                stack.Push((node, true));

                foreach (var child in children[node])
                    stack.Push((child, false));
            
            }
            else
            {
                ProcessNode(node);
            }
        }

        return score[0];
        
        void ProcessNode(int i)
        {
            if (minScores[i] != int.MaxValue)
            {
                if (op[i] == 1 || minScores[i] < 0)
                    score[i] -= minScores[i];
            }

            if (parent[i] is int p && p == -1)
                return;

            score[p] += score[i];
            minScores[p] = Math.Min(minScores[p], score[i]);
        }

        List<int>[] BuildAdjacencyArr()
        {
            var arr = new List<int>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            for (var i = 1; i < n; i++)
            {
                var p = parent[i];
                arr[p].Add(i);
            }

            return arr;
        }
    }
}