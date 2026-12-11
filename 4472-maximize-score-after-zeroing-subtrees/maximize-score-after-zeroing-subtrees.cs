public class Solution
{
    public int MaxScore(int[] parent, int[] op, int[] score)
    {
        var n = parent.Length;
        var minChildScore = new int[n];
        var children = BuildChildrenArr();
        var stack = new Stack<(int, bool)>(n);

        Array.Fill(minChildScore, int.MaxValue);
        stack.Push((0, false));

        while (stack.Count > 0)
        {
            var (node, visited) = stack.Pop();

            if (visited)
            {
                ProcessNode(node);
                continue;
            }

            stack.Push((node, true));

            foreach (var child in children[node])
                stack.Push((child, false));
        }

        return score[0];

        void ProcessNode(int i)
        {
            var min = minChildScore[i];

            if (op[i] == 1 && min != int.MaxValue || min < 0)
                score[i] -= minChildScore[i];

            if (parent[i] is int p && p == -1)
                return;

            if (minChildScore[p] > score[i])
                minChildScore[p] = score[i];

            score[p] += score[i];
        }

        int[][] BuildChildrenArr()
        {
            var arr = new int[n][];
            var index = new int[n];

            for (var i = 1; i < n; i++)
            {
                var p = parent[i];
                index[p] += 1;
            }

            for (var i = 0; i < n; i++)
            {
                arr[i] = new int[index[i]];
            }

            Array.Clear(index);

            for (var i = 1; i < n; i++)
            {
                var p = parent[i];
                arr[p][index[p]++] = i;
            }

            return arr;
        }
    }
}