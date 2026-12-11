public class Solution
{
    public int MaxScore(int[] parent, int[] op, int[] score)
    {
        var n = parent.Length;
        var pending = new Queue<int>(n);
        var minChildScore = new int[n];
        var childrenCount = new int[n];

        Array.Fill(minChildScore, int.MaxValue);

        for (var i = 1; i < n; i++)
            childrenCount[parent[i]]++;

        for (var i = 0; i < n; i++)
            if (childrenCount[i] == 0)
                pending.Enqueue(i);

        while (pending.TryDequeue(out var node))
        {
            var p = parent[node];
            var min = minChildScore[node];

            if (op[node] == 1 && min != int.MaxValue || min < 0)
                score[node] -= minChildScore[node];

            if (p == -1)
                continue;

            score[p] += score[node];

            if (minChildScore[p] > score[node])
                minChildScore[p] = score[node];

            if (p != -1 && --childrenCount[p] == 0)
                pending.Enqueue(p);
        }

        return score[0];
    }
}